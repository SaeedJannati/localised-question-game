using System;
using GreenTomato.General;
using GreenTomato.Localisation;
using Src.MainScene.CurrentSelectedCardsManagers;
using UnityEngine;
using Zenject;

namespace Src.MainScene.UI
{
    public class MainMenuUi: MonoBehaviour
    {
        [SerializeField] SettingsUI _settingsUI;
        [Inject] ICurrentSelectedCardsManager _currentSelectedCardsManager;
        [SerializeField] private GameObject _needMoreCardsText;
        [SerializeField] private GameObject _playButton;
        private void Awake()
        {
            LocalisationManager.GetKeys();
        }

        private void OnEnable()
        {
            _currentSelectedCardsManager.onSelectedCardCountChange+= OnSelectedCardCountChange;
            OnSelectedCardCountChange(_currentSelectedCardsManager.GetCardsCount());
        }

        private void OnSelectedCardCountChange(int cardCount)
        {
            bool hasEnough = cardCount >= 10;
            _needMoreCardsText.SetActive(!hasEnough);
            _playButton.SetActive(hasEnough);
        }

        private void OnDisable()
        {
            _currentSelectedCardsManager.onSelectedCardCountChange-= OnSelectedCardCountChange;
        }

        public void OnSettingsButtonClicked()
        {
            _settingsUI.Open();
        }

        public void OnPlayButtonClicked()
        {
            GtLogger.Log("Hmmm, pretend that we are starting the game... :)",GtLogger.Colours.lightViolet);
        }
    }
}