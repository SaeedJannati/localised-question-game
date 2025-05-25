using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif


namespace GreenTomato.Localisation.Editor
{
    public class LocalisationEditor : SerializedScriptableObject
    {
        [ValueDropdown("GetLanguages")]
        public string languageCode;

        private static IEnumerable<string> GetLanguages()
        {
            return new List<string> { "en", "ru" };
        }

        [TableList(AlwaysExpanded = true)]
        public List<LocalisationItem> items = new();

        [Button(ButtonSizes.Large)]
        public void LoadFromJson()
        {
            var path = $"Assets/Resources/Localisation/localisation_{languageCode}.json";
            if (!File.Exists(path))
            {
                Debug.LogWarning($"Localisation file not found: {path}");
                return;
            }

            var json = File.ReadAllText(path);
            items = JsonConvert.DeserializeObject<List<LocalisationItem>>(json) ?? new List<LocalisationItem>();
        }

        [Button(ButtonSizes.Large)]
        public void SaveToJson()
        {
            var json = JsonConvert.SerializeObject(items, Formatting.Indented);
            var path = $"Assets/Resources/Localisation/localisation_{languageCode}.json";
            File.WriteAllText(path, json);
            AssetDatabase.Refresh();
            Debug.Log($"Localisation saved to {path}");
        }

        [MenuItem("Green Tomato/Localisation Editor")]
        private static void OpenEditor()
        {
            var window = CreateInstance<LocalisationEditor>();
            Sirenix.OdinInspector.Editor.OdinEditorWindow.InspectObject(window);
        }
    }
}