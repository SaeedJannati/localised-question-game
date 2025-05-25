using System;
using GreenTomato.General;
using Newtonsoft.Json;
using UnityEngine;

namespace GreenTomato.LocalConfig
{
    public static class LocalConfigManager
    {
        const string playerConfigKey = "PlayerConfig";

        public static void SavePlayerConfig(PlayerConfig playerConfig)
        {
            SavePref(playerConfigKey, playerConfig);
        }

        public static PlayerConfig LoadPlayerConfig()
        {
            if (!PlayerPrefs.HasKey(playerConfigKey))
                return new PlayerConfig();
            return LoadPref<PlayerConfig>(playerConfigKey);
        }


        private static T LoadPref<T>(string key)
        {
            try
            {
                if (PlayerPrefs.HasKey(key))
                {
                    var rawData = PlayerPrefs.GetString(key);
                    return JsonConvert.DeserializeObject<T>(rawData);
                }

                return default;
            }
            catch (Exception e)
            {
                GtLogger.Log("Failed to load player config: " + e.Message, 255, 0, 0);
                return default;
            }
        }

        private static bool SavePref<T>(string key, T data)
        {
            try
            {
                var rawData = JsonConvert.SerializeObject(data);
                PlayerPrefs.SetString(key, rawData);
                return true;
            }
            catch (Exception e)
            {
                GtLogger.Log("Failed to save player config: " + e.Message, 255, 0, 0);
                return false;
            }
        }
    }
}