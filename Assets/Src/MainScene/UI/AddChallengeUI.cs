using System;
using System.Threading.Tasks;
using DG.Tweening;
using GreenTomato.Data;
using GreenTomato.General;
using GreenTomato.LocalConfig;
using Src.Persistant.Data;
using Src.Persistant.Repository;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Src.MainScene.UI
{
    public class AddChallengeUI : MonoBehaviour
    {
        [SerializeField]private TMP_InputField _challengeNameInputField;
        [SerializeField]private Button _addChallengeButton;
        [SerializeField]private CanvasGroup _canvasGroup;
        [SerializeField] private string _packageId;
        [Inject] private IChallengeRepository _challengeRepository;
        [Inject] private IPackageRepository _packageRepository;
        [Inject] private ILanguageRepository _languageRepository;
        private const int minChallengeLength = 7;
        private const int maxPackageNameLength = 200;
        public Action<string> OnChallengeAdded;

        private void OnEnable()
        {
            _challengeNameInputField.text = string.Empty;
            _addChallengeButton.interactable = false;
        }

        public void OnTextFieldValueChanged(string value)
        {
            var isValid = _challengeNameInputField.text.Length is <= maxPackageNameLength and >= minChallengeLength;
            _addChallengeButton.interactable = isValid;
        }

        public void OnAddClick()
        {
            var chosenLanguage = LocalConfigManager.LoadPlayerConfig().ChosenLanguage;
            var languageId = _languageRepository.GetLanguageIdByShortName(chosenLanguage);
            var challengeDescription = _challengeNameInputField.text;
            var package = _packageRepository.GetPackage(_packageId, languageId);
            var challenge = new Challenge()
            {
                Name = package.LocalisedName,
               PackageId = _packageId
            };
            _challengeRepository.CreateChallenge(challenge);
        
            var localisedChallenge = new ChallengeLocalisation()
            {
                ChallengeId = challenge.Id,
                LocalisedName = challengeDescription,
                LocalisedDescription = challengeDescription,
                LanguageId = languageId
            };
            _challengeRepository.CreateChallengeLocalisation(localisedChallenge);
            OnChallengeAdded?.Invoke(package.Id);
            Close();
        }

        public async void Close()
        {
            await Fade(false);
            gameObject.SetActive(false);
        }

        public async void Open(string packageId)
        {
            _packageId = packageId;
            gameObject.SetActive(true);
            await Fade(true);
        }

        private async Task Fade(bool fadeIn)
        {
            var initAlpha = fadeIn ? 0.0f : 1.0f;
            var destAlpha = fadeIn ? 1.0f : 0.0f;
            _canvasGroup.alpha = initAlpha;
            _canvasGroup.DOFade(destAlpha, .3f).SetEase(Ease.InOutBounce);
            await Task.Delay(200);
            _canvasGroup.alpha = destAlpha;
        }
    }
}