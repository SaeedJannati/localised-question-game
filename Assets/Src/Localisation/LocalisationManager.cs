namespace GreenTomato.Localisation
{
    using System.Collections.Generic;
    using UnityEngine;

    public class LocalisationManager : MonoBehaviour
    {
        public static LocalisationManager Instance;
        private Dictionary<string, string> _dict;

        public void Load(string langCode)
        {
            var json = Resources.Load<TextAsset>($"localization_{langCode}");
            var wrapper = JsonUtility.FromJson<Wrapper>("{\"items\":" + json.text + "}");
            _dict = new Dictionary<string, string>();
            foreach (var item in wrapper.items)
                _dict[item.key] = item.value;
        }

        public string Get(string key) =>
            _dict != null && _dict.TryGetValue(key, out var val) ? val : $"#{key}#";

        [System.Serializable]
        private class Wrapper
        {
            public LocalisationItem[] items;
        }

        void Awake() => Instance = this;
    }

}