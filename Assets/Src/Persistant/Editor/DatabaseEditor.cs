using System.Collections.Generic;
using System.Linq;
using GreenTomato.Data;
using Sirenix.OdinInspector;
using Src.Persistant.Data;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace GreenTomato.Editor
{
    public class DatabaseEditor : SerializedScriptableObject
    {
        public int languageId = 1;

        // --- Package Section ---
        [BoxGroup("Packages")] public string packages_packageId;
        [BoxGroup("Packages")] public PackageLocalisation packageLocalisation;
        [BoxGroup("Packages"), TableList(AlwaysExpanded = true)]
        public List<Package> packages = new();

        [BoxGroup("Packages")] public List<PackageDto> retrievedPackages = new();

     

        // --- Challenge Section ---
        [BoxGroup("Challenges")] public string challenges_packageId;
        [BoxGroup("Challenges")] public string challenges_challengeId;
        [BoxGroup("Challenges")] public string challenges_likeFilter;
        [BoxGroup("Challenges")]
        public ChallengeLocalisation challengeLocalisation;
        [BoxGroup("Challenges"), Range(5, 10)] public int challenges_randomChallengeCount = 5;
        [BoxGroup("Challenges"), TableList(AlwaysExpanded = true)]
        public List<Challenge> challenges = new();
        [BoxGroup("Challenges"), TableList(AlwaysExpanded = true)]
        public List<ChallengeDto> retrievedChallenges = new();

       

        // --- Language Section ---
        [BoxGroup("Languages"), TableList(AlwaysExpanded = true)]
        public List<Language> languages = new();

        private DataService _dataService;
        private PackageRepository _packageRepository;
        private ChallengeRepository _challengeRepository;

        #region package methods

        [BoxGroup("Packages"), Button(ButtonSizes.Large)]
        public void LoadPackages()
        {
            EnsureServices();
            retrievedPackages = _packageRepository.GetAllPackages(languageId);
        }

        [BoxGroup("Packages"), Button(ButtonSizes.Large)]
        public void SavePackages()
        {
            EnsureServices();
            foreach (var pkg in packages)
            {
                if (_packageRepository.PackageExists(pkg.Id))
                    _packageRepository.UpdatePackage(pkg);
                else
                    _packageRepository.CreatePackage(pkg);
            }

            AssetDatabase.Refresh();
            Debug.Log("Packages saved to database.");
        }

        [BoxGroup("Packages"), Button(ButtonSizes.Large)]
        public void AddNewPackage()
        {
            packages.Add(new Package { Name = "New Package" });
        }

        [BoxGroup("Packages"), Button(ButtonSizes.Large)]
        public void DeletePackageViaId()
        {
            EnsureServices();
            _packageRepository.DeletePackage(packages_packageId);
        }
        [BoxGroup("Packages"), Button(ButtonSizes.Large)]
        public void AddPackageLocalisation()
        {
            EnsureServices();
            _packageRepository.UpsertLocalisedPackage(packageLocalisation);
        }
        #endregion


        #region Challenge Methods

        [BoxGroup("Challenges"), Button(ButtonSizes.Large)]
        public void GetPackageChallenges()
        {
            EnsureServices();
            retrievedChallenges = _challengeRepository.GetChallengesByPackageId(challenges_packageId, languageId);
        }

        [BoxGroup("Challenges"), Button(ButtonSizes.Large)]
        public void GetRandomChallenges()
        {
            EnsureServices();
            retrievedChallenges =
                _challengeRepository.GetRandomChallengesFromPackage(challenges_packageId, languageId,
                    challenges_randomChallengeCount);
        }

        [BoxGroup("Challenges"), Button(ButtonSizes.Large)]
        public void GetChallengesWithLikeFilter()
        {
            EnsureServices();
            retrievedChallenges =
                _challengeRepository.GetChallengesWithLikeFilter(languageId, challenges_packageId,
                    challenges_likeFilter);
        }

        [BoxGroup("Challenges"), Button(ButtonSizes.Large)]
        public void LoadChallenges()
        {
            EnsureServices();
            challenges = _dataService.Connection.Table<Challenge>().ToList();
        }

        [BoxGroup("Challenges"), Button(ButtonSizes.Large)]
        public void SaveChallenges()
        {
            EnsureServices();
            foreach (var ch in challenges)
            {
                _challengeRepository.CreateChallenge(ch);
            }

            AssetDatabase.Refresh();
            Debug.Log("Challenges saved to database.");
        }

        [BoxGroup("Challenges"), Button(ButtonSizes.Large)]
        public void AddNewChallenge()
        {
            EnsureServices();
            challenges.Add(new Challenge { Name = "New Challenge" });
        }

        [BoxGroup("Challenges"), Button(ButtonSizes.Large)]
        public void DeleteChallengeViaId()
        {
            EnsureServices();
            _challengeRepository.DeleteChallenge(challenges_challengeId);
        }

        [BoxGroup("Challenges"), Button(ButtonSizes.Large)]
        public void UpdateFirstChallengeInList()
        {
            EnsureServices();
            _challengeRepository.UpdateChallenge(challenges.FirstOrDefault());
        }  
        [BoxGroup("Challenges"), Button(ButtonSizes.Large)]
        public void AddChallengeLocalisation()
        {
            EnsureServices();
            _challengeRepository.UpsertLocalisedChallenge(challengeLocalisation);
        }

        #endregion


        #region Language Methods

        [BoxGroup("Languages"), Button(ButtonSizes.Large)]
        public void LoadLanguages()
        {
            EnsureServices();
            languages = _dataService.Connection.Table<Language>().ToList();
        }

        [BoxGroup("Languages"), Button(ButtonSizes.Large)]
        public void SaveLanguages()
        {
            EnsureServices();
            foreach (var lang in languages)
            {
                _dataService.Connection.InsertOrReplace(lang);
            }

            AssetDatabase.Refresh();
            Debug.Log("Languages saved to database.");
        }

        [BoxGroup("Languages"), Button(ButtonSizes.Large)]
        public void AddNewLanguage()
        {
            languages.Add(new Language { Name = "New Language", ShortName = "xx" });
        }

        [BoxGroup("Languages"), Button(ButtonSizes.Large)]
        public void DeleteLastLanguage()
        {
            if (languages.Count > 0)
            {
                var lang = languages[^1];
                EnsureServices();
                _dataService.Connection.Execute("DELETE FROM Language WHERE Id = ?", lang.Id);
                languages.RemoveAt(languages.Count - 1);
            }
        }

        private void EnsureServices()
        {
            _dataService ??= new DataService("mydatabase.db");
            _packageRepository ??= new PackageRepository(_dataService);
            _challengeRepository ??= new ChallengeRepository(_dataService, _packageRepository);
        }

        [MenuItem("Green Tomato/Database Editor")]

        #endregion

        private static void OpenEditor()
        {
            var window = CreateInstance<DatabaseEditor>();
            Sirenix.OdinInspector.Editor.OdinEditorWindow.InspectObject(window);
        }
    }
}