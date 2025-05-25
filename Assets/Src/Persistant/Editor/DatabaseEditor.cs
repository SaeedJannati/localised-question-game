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
        // --- Package Section ---
        [BoxGroup("Packages"), TableList(AlwaysExpanded = true)]
        public List<Package> packages = new();

        // --- Challenge Section ---
        [BoxGroup("Challenges"), TableList(AlwaysExpanded = true)]
        public List<Challenge> challenges = new();

        // --- Language Section ---
        [BoxGroup("Languages"), TableList(AlwaysExpanded = true)]
        public List<Language> languages = new();

        private DataService _dataService;
        private PackageRepository _packageRepository;
        private ChallengeRepository _challengeRepository;

        // --- Package Methods ---
        [BoxGroup("Packages"), Button(ButtonSizes.Large)]
        public void LoadPackages()
        {
            EnsureServices();
            packages = _dataService.Connection.Table<Package>().ToList();
        }

        [BoxGroup("Packages"), Button(ButtonSizes.Large)]
        public void SavePackages()
        {
            EnsureServices();
            foreach (var pkg in packages)
            {
                if (_packageRepository.PackageExists(pkg.Id))
                    _dataService.Connection.Update(pkg);
                else
                    _dataService.Connection.Insert(pkg);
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
        public void DeleteLastPackage()
        {
            if (packages.Count > 0)
            {
                var pkg = packages[^1];
                EnsureServices();
                _packageRepository.DeletePackage(pkg.Id);
                packages.RemoveAt(packages.Count - 1);
            }
        }

        // --- Challenge Methods ---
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
                _dataService.Connection.InsertOrReplace(ch);
            }
            AssetDatabase.Refresh();
            Debug.Log("Challenges saved to database.");
        }

        [BoxGroup("Challenges"), Button(ButtonSizes.Large)]
        public void AddNewChallenge()
        {
            challenges.Add(new Challenge { Name = "New Challenge" });
        }

        [BoxGroup("Challenges"), Button(ButtonSizes.Large)]
        public void DeleteLastChallenge()
        {
            if (challenges.Count > 0)
            {
                var ch = challenges[^1];
                EnsureServices();
                _dataService.Connection.Execute("DELETE FROM Challenge WHERE Id = ?", ch.Id);
                challenges.RemoveAt(challenges.Count - 1);
            }
        }

        // --- Language Methods ---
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
        private static void OpenEditor()
        {
            var window = CreateInstance<DatabaseEditor>();
            Sirenix.OdinInspector.Editor.OdinEditorWindow.InspectObject(window);
        }
    }
}