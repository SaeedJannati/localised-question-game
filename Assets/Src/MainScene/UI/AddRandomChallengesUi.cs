using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using GreenTomato.Data;
using GreenTomato.LocalConfig;
using Src.Persistant.Data;
using Src.Persistant.Repository;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Src.MainScene.UI
{
    public class AddRandomChallengesUi : MonoBehaviour
    {
        [SerializeField] private List<Button> _countButtons;
        [SerializeField] private List<TMP_Text> _countButtonTexts;
        [SerializeField] CanvasGroup _canvasGroup;
        [Inject] private IPackageRepository _packageRepository;
        [Inject] private IChallengeRepository _challengeRepository;
        [Inject] private ILanguageRepository _languageRepository;
        private string _packageId;
        private int _challengeCountToAdd;
        public Action<string> OnRandomChallengesAdded;

        public void OnCountClick(int count)
        {
            _challengeCountToAdd = (count+1) * 5;
            for (int i = 0; i < _countButtons.Count; i++)
            {
                _countButtons[i].interactable = i != count;
                _countButtonTexts[i].color = i == count ? Color.white : Color.black;
            }
        }

        public void OnAddClick()
        {
            var chosenLanguage = LocalConfigManager.LoadPlayerConfig().ChosenLanguage;
            var languageId = _languageRepository.GetLanguageIdByShortName(chosenLanguage);

            var randomPackageId = _packageRepository.GetRandomPackageId();
            var challengesToAdd =
                _challengeRepository.GetRandomChallengesFromPackage(randomPackageId, languageId, _challengeCountToAdd);
            var package= _packageRepository.GetPackage(_packageId, languageId);
            challengesToAdd.ForEach(chall =>
            {
                var challenge = new Challenge()
                {
                    Name = package.LocalisedName,
                    PackageId = _packageId
                };
                _challengeRepository.CreateChallenge(challenge);
        
                var localisedChallenge = new ChallengeLocalisation()
                {
                    ChallengeId = challenge.Id,
                    LocalisedName = package.LocalisedName,
                    LocalisedDescription = chall.LocalisedDescription,
                    LanguageId = languageId
                };
                _challengeRepository.CreateChallengeLocalisation(localisedChallenge);
            });
            OnRandomChallengesAdded?.Invoke(_packageId);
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
            OnCountClick(0);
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