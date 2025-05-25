using SQLite4Unity3d;
using UnityEngine;
#if !UNITY_EDITOR
using System.Collections;
using System.IO;
#endif
using System.Collections.Generic;
using System.Linq;
using GreenTomato.Data;
using GreenTomato.General;
using Newtonsoft.Json;

public class DataService
{
    public SQLiteConnection Connection { get; private set; }

    public DataService()
    {
        string DatabaseName = "GreenTomato.db";
#if UNITY_EDITOR
        var dbPath = string.Format(@"Assets/StreamingAssets/{0}", DatabaseName);
#else
        // check if file exists in Application.persistentDataPath
        var filepath = string.Format("{0}/{1}", Application.persistentDataPath, DatabaseName);

        if (!File.Exists(filepath))
        {
            Debug.Log("Database not in Persistent path");
            // if it doesn't ->
            // open StreamingAssets directory and load the db ->

#if UNITY_ANDROID 
            var loadDb =
 new WWW("jar:file://" + Application.dataPath + "!/assets/" + DatabaseName);  // this is the path to your StreamingAssets in android
            while (!loadDb.isDone) { }  // CAREFUL here, for safety reasons you shouldn't let this while loop unattended, place a timer and error check
            // then save to Application.persistentDataPath
            File.WriteAllBytes(filepath, loadDb.bytes);
#elif UNITY_IOS
                 var loadDb =
 Application.dataPath + "/Raw/" + DatabaseName;  // this is the path to your StreamingAssets in iOS
                // then save to Application.persistentDataPath
                File.Copy(loadDb, filepath);
#elif UNITY_WP8
                var loadDb =
 Application.dataPath + "/StreamingAssets/" + DatabaseName;  // this is the path to your StreamingAssets in iOS
                // then save to Application.persistentDataPath
                File.Copy(loadDb, filepath);

#elif UNITY_WINRT
		var loadDb =
 Application.dataPath + "/StreamingAssets/" + DatabaseName;  // this is the path to your StreamingAssets in iOS
		// then save to Application.persistentDataPath
		File.Copy(loadDb, filepath);
		
#elif UNITY_STANDALONE_OSX
		var loadDb =
 Application.dataPath + "/Resources/Data/StreamingAssets/" + DatabaseName;  // this is the path to your StreamingAssets in iOS
		// then save to Application.persistentDataPath
		File.Copy(loadDb, filepath);
#else
	var loadDb =
 Application.dataPath + "/StreamingAssets/" + DatabaseName;  // this is the path to your StreamingAssets in iOS
	// then save to Application.persistentDataPath
	File.Copy(loadDb, filepath);

#endif

            Debug.Log("Database written");
        }

        var dbPath = filepath;
#endif
        Connection = new SQLiteConnection(dbPath, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create);
        Connection.Execute("PRAGMA foreign_keys = ON;");
        GtLogger.Log("Final PATH: " + dbPath, GtLogger.Colours.lightBlue);
        CreateDB();
        SeedDataBase();
    }


    public void CreateDB()
    {
        Connection.Execute("PRAGMA foreign_keys = ON;");


        Connection.Execute(@"
        CREATE TABLE IF NOT EXISTS Package (
            Id TEXT PRIMARY KEY,
            Name TEXT
        );
    ");
        Connection.Execute(@"
CREATE TABLE IF NOT EXISTS       Language (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            ShortName TEXT NOT NULL UNIQUE,
            Name TEXT NOT NULL
        );    
");


        Connection.Execute(@"
        CREATE TABLE IF NOT EXISTS Challenge (
            Id TEXT PRIMARY KEY,
            PackageId TEXT,
            Name TEXT,
            FOREIGN KEY(PackageId) REFERENCES Package(Id) ON DELETE CASCADE
        );
    ");


        Connection.Execute(@"
        CREATE TABLE IF NOT EXISTS ChallengeLocalisation (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            ChallengeId TEXT,
            LanguageId INTEGER,
            LocalisedName TEXT,
            LocalisedDescription TEXT,
            FOREIGN KEY(ChallengeId) REFERENCES Challenge(Id) ON DELETE CASCADE,
            FoREIGN KEY(LanguageId) REFERENCES Language(Id) ON DELETE CASCADE
        );
    ");
        Connection.Execute(@"
        CREATE TABLE IF NOT EXISTS PackageLocalisation (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            PackageId TEXT,
            LanguageId INTEGER,
            LocalisedName TEXT,
            LocalisedDescription TEXT,
            FOREIGN KEY(PackageId) REFERENCES Package(Id) ON DELETE CASCADE,
            FOREIGN KEY(LanguageId) REFERENCES Language(Id) ON DELETE CASCADE
        );");
    }

    private void SeedDataBase()
    {
        SeedLanguages();
        SeedPackages();
        SeedPackageLocalisations();
        SeedChallenges();
    }

    private void SeedLanguages()
    {
        var languagesCount = Connection.Table<Language>().Count();
        if (languagesCount > 0)
            return;
        var languages = new List<Language>
        {
            new Language { Id = 1, ShortName = "en", Name = "English" },
            new Language { Id = 2, ShortName = "ru", Name = "Russian" },
        };
        Connection.InsertAll(languages);
    }

    private void SeedPackageLocalisations()
    {
        var packageLocalisationsCount = Connection.Table<PackageLocalisation>().Count();
        if (packageLocalisationsCount > 0)
            return;
        var package = Connection.Table<Package>().FirstOrDefault();
        var packageLocalisation = new PackageLocalisation
        {
            PackageId = package?.Id,
            LanguageId = 1, // English
            LocalisedName = package?.Name,
            LocalisedDescription = "This is a random package"
        };
        Connection.Insert(packageLocalisation);
    }

    private void SeedPackages()
    {
        var packagesCount = Connection.Table<Package>().Count();
        if (packagesCount > 0)
            return;
        var package = new Package() { Name = "Random Package" };
        Connection.Insert(package);
    }

    private void SeedChallenges()
    {
        var challengesCount = Connection.Table<Challenge>().Count();
        if (challengesCount > 0)
            return;
        var challengesResource = Resources.Load("DatabaseSeed/Challenges/random_challenges");
        var textAsset = challengesResource as TextAsset;
        var challengesData = JsonConvert.DeserializeObject<ChallengeSeedData>(textAsset.text);
        GtLogger.Log(challengesData.RandomChallenges.Length);
        var randomPackage = Connection.Table<Package>().Where(p => p.Name == "Random Package")
            .FirstOrDefault();
        GtLogger.Log("Random Package ID: " + randomPackage);
        List<ChallengeLocalisation> challengeLocalisations = new List<ChallengeLocalisation>();
        for (int i = 0, e = challengesData.RandomChallenges.Length; i < e; i++)
        {
            var challengeEntity = new Challenge
            {
                PackageId = randomPackage.Id,
                Name = $"Random Challenge {i}",
            };
            Connection.Insert(challengeEntity);
            challengeLocalisations.Add(new ChallengeLocalisation
            {
                ChallengeId = challengeEntity.Id,
                LanguageId = 1, // English
                LocalisedName = challengeEntity.Name,
                LocalisedDescription = challengesData.RandomChallenges[i].English
            });
            challengeLocalisations.Add(new ChallengeLocalisation
            {
                ChallengeId = challengeEntity.Id,
                LanguageId = 2, // Russian
                LocalisedName = challengeEntity.Name,
                LocalisedDescription = challengesData.RandomChallenges[i].Russian
            });
        }

        Connection.InsertAll(challengeLocalisations);
    }
}