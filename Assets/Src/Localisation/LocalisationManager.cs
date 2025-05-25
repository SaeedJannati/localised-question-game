using System.Linq;
using GreenTomato.LocalConfig;
using System.Collections.Generic;
using GreenTomato.General;
using Newtonsoft.Json;
using UnityEngine;

namespace GreenTomato.Localisation
{
    public static class LocalisationManager
    {
        private static Dictionary<string, string> _dict;

        public static void Load(string langCode)
        {
            var json = Resources.Load<TextAsset>($"Localisation/localisation_{langCode}");
            var wrapper = JsonUtility.FromJson<Wrapper>("{\"items\":" + json.text + "}");
            _dict = new Dictionary<string, string>();
            GtLogger.Log(JsonConvert.SerializeObject(_dict, Formatting.Indented));
            foreach (var item in wrapper.items)
                _dict[item.key] = item.value;
        }

        public static string Get(string key) =>
            _dict != null && _dict.TryGetValue(key, out var val) ? val : $"{key}";

        public static List<string> GetKeys(bool reload=false)
        {
            if ( reload||_dict is null || _dict.Count == 0)
            {
                var playerConfig = LocalConfigManager.LoadPlayerConfig();
                var langCode = playerConfig?.ChosenLanguage ?? "en";
                Load(langCode);
            }

            return _dict.Keys.ToList();
        }

        [System.Serializable]
        private class Wrapper
        {
            public LocalisationItem[] items;
        }
    }
}