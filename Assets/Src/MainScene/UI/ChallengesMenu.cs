using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using GreenTomato.Data;
using GreenTomato.LocalConfig;
using Sirenix.OdinInspector;
using Src.MainScene.CurrentSelectedCardsManagers;
using Src.MainScene.UI;
using Src.Persistant.Data;
using Src.Persistant.Repository;
using TMPro;
using UnityEngine;
using Zenject;

namespace GreenTomato.General
{
    public class ChallengesMenu : MonoBehaviour
    {
        [Inject] private IPackageRepository _packageRepository;
        [Inject] private IChallengeRepository _challengeRepository;
        [Inject] private ILanguageRepository _languageRepository;
        [Inject] private AddressableLoader _addressableLoader;
        [Inject] private ICurrentSelectedCardsManager _currentSelectedCardsManager;
        [Inject] private AddChallengeUI _addChallengeUI;
        [Inject] private AddRandomChallengesUi _addRandomChallengesUi;
        [Inject] private RemovePanelUI _removePanelUI;
        [SerializeField] private TMP_Text _textPacakgeTitle;
        [SerializeField] private TMP_Text _textCardsInfo;
        [SerializeField] private TMP_InputField _inputFieldSearch;
        [SerializeField] private CustomToggle _selectAllToggle;
        [SerializeField] string _packageId;
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField, InlineEditor] private ChallengesMenuModel _model;
        [SerializeField] private Transform _challengesParent;
        [SerializeField] private List<ChallengeUi> _challengesUi;
        public Action OnClose { get; set; }
        private int _challengeCount;

        public void Initialise()
        {
            var chosenLanguage = LocalConfigManager.LoadPlayerConfig().ChosenLanguage;
            var languageId = _languageRepository.GetLanguageIdByShortName(chosenLanguage);
            var challenges = _challengeRepository.GetChallengesByPackageId(_packageId, languageId);
            var package = _packageRepository.GetPackage(_packageId, languageId);
            _challengeCount = _packageRepository.GetChallengeCount(_packageId);
            _textPacakgeTitle.text = package.LocalisedName;
            FillCardsInfoText();
            FillChallenges(challenges);
        }

        private void Start()
        {
            _currentSelectedCardsManager.onSelectedCardCountChange += OnSelectedCardsCountChange;
            _addRandomChallengesUi.OnRandomChallengesAdded += OnRandomChallengesAdded;
            _removePanelUI.OnRemove += OnRemovePanelRemove;
        }

        private void OnRemovePanelRemove((bool isPackge, string id) info)
        {
            if (info.isPackge)
            {
                Close();
                return;
            }

            Initialise();
        }

        private void OnRandomChallengesAdded(string packageId)
        {
            Initialise();
        }

        private void OnDestroy()
        {
            _currentSelectedCardsManager.onSelectedCardCountChange -= OnSelectedCardsCountChange;
            _addRandomChallengesUi.OnRandomChallengesAdded -= OnRandomChallengesAdded;
            _removePanelUI.OnRemove -= OnRemovePanelRemove;
        }


        private void OnEnable()
        {
            _selectAllToggle.OnToggle += OnSelectAllToggle;
            _addChallengeUI.OnChallengeAdded += OnChallengeAdded;
        }

        private void OnSelectedCardsCountChange(int cardsCount)
        {
            FillCardsInfoText();
        }

        private void FillCardsInfoText()
        {
            _textCardsInfo.text =
                $"{_currentSelectedCardsManager.GetCardsInPackageCount(_packageId)}/{_challengeCount}";
        }

        private void OnSelectAllToggle(bool isOn)
        {
            _challengesUi.ForEach(c => { c.OnToggle(isOn); });
        }

        private void OnDisable()
        {
            _selectAllToggle.OnToggle -= OnSelectAllToggle;
            _addChallengeUI.OnChallengeAdded -= OnChallengeAdded;
        }

        private void OnChallengeAdded(string challengeId)
        {
            Initialise();
        }

        public void OnValueChange(string text)
        {
            if (text.Length == 0)
            {
                Initialise();
            }
        }

        public void OnSearchClick()
        {
            if (_inputFieldSearch.text.Length < 3)
            {
                GtLogger.Log("Search text must be at least 3 characters long", GtLogger.Colours.lightRed);
                return;
            }

            var chosenLanguage = LocalConfigManager.LoadPlayerConfig().ChosenLanguage;
            var languageId = _languageRepository.GetLanguageIdByShortName(chosenLanguage);
            var challenges =
                _challengeRepository.GetChallengesWithLikeFilter(languageId, _packageId, _inputFieldSearch.text);
            FillChallenges(challenges);
        }

        public void OnRandomButtonClick()
        {
            _addRandomChallengesUi.Open(_packageId);
        }

        public async void Open(string packageId)
        {
            gameObject.SetActive(true);
            await Fade(true);
            _packageId = packageId;
            Initialise();
        }

        public async void Close()
        {
            ClearChallenges();
            OnClose?.Invoke();
            await Fade(false);
            gameObject.SetActive(false);
        }

        private async Task Fade(bool fadeIn)
        {
            var initAlpha = fadeIn ? 0.0f : 1.0f;
            var destAlpha = fadeIn ? 1.0f : 0.0f;
            _canvasGroup.alpha = initAlpha;
            _canvasGroup.DOFade(destAlpha, .2f).SetEase(Ease.InOutBounce);
            await Task.Delay(200);
            _canvasGroup.alpha = destAlpha;
        }

        private void ClearChallenges()
        {
            _challengesUi.Clear();
            _challengesParent.ClearChildren();
        }

        private async Task FillChallenges(List<ChallengeDto> challenges)
        {
            ClearChallenges();

            var challengePrefab = await _addressableLoader.LoadAssetReference(_model.ChallengeUI);
            if (!challengePrefab.TryGetComponent(out ChallengeUi challengeUiPrefab))
                return;

            foreach (var challenge in challenges)
            {
                var challengeUi = Instantiate(challengeUiPrefab, _challengesParent);
                challengeUi.Initialise(challenge, _currentSelectedCardsManager, _removePanelUI);
                _challengesUi.Add(challengeUi);
            }
        }

        public void OnDeletePackageClick()
        {
            _removePanelUI.Open(true, _packageId);
        }

        public void OnCreateCustomChallengeClick()
        {
            _addChallengeUI.Open(_packageId);
        }
    }
}