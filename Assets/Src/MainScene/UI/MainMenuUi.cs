using System;
using GreenTomato.Localisation;
using UnityEngine;

namespace Src.MainScene.UI
{
    public class MainMenuUi: MonoBehaviour
    {
        [SerializeField] SettingsUI _settingsUI;
        private void Awake()
        {
            LocalisationManager.GetKeys();
        }

        public void OnSettingsButtonClicked()
        {
            _settingsUI.gameObject.SetActive(true);
        }
        
    }
}