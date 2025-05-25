using System;
using GreenTomato.Localisation;
using UnityEngine;

namespace Src.MainScene.UI
{
    public class MainMenuUi: MonoBehaviour
    {
        private void Awake()
        {
            LocalisationManager.GetKeys();
        }

        [SerializeField] SettingsUI _settingsUI;
        public void OnSettingsButtonClicked()
        {
            _settingsUI.gameObject.SetActive(true);
        }
    }
}