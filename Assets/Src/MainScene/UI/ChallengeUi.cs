using System.Collections;
using System.Threading.Tasks;
using GreenTomato.Data;
using GreenTomato.General;
using Sirenix.OdinInspector;
using Src.MainScene.CurrentSelectedCardsManagers;
using Src.MainScene.CurrentSelectedCardsManagers.Dto;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Src.MainScene.UI
{
    public class ChallengeUi : MonoBehaviour
    {
        [SerializeField, InlineEditor] ChallengeUiModel _model;
        [SerializeField] private TMP_Text _textTitle;
        [SerializeField] private TMP_Text _textDescription;
        [SerializeField] private CustomToggle _customToggle;
        [SerializeField] private Image _backImage;
        [SerializeField] private string _challengeId;
        [SerializeField] private string _packageId;
        [SerializeField] bool _isSelected;
        [SerializeField] VerticalLayoutGroup _verticalLayout;
        private ICurrentSelectedCardsManager _selectedCardsManager;
        private RemovePanelUI _removePanelUI;

        private void OnEnable()
        {
            _customToggle.OnToggle += OnToggle;
        }

        private void OnDisable()
        {
            _customToggle.OnToggle -= OnToggle;
        }

        public void Initialise(ChallengeDto challenge, ICurrentSelectedCardsManager selectedCardsManager,RemovePanelUI removePanelUI)
        {
            _textTitle.text = challenge.LocalisedName;
            _textDescription.text = challenge.LocalisedDescription;
            _challengeId = challenge.Id;
            _packageId = challenge.PackageId;
            _selectedCardsManager = selectedCardsManager;
            _isSelected = _selectedCardsManager.HasChallenge(_challengeId);
            _removePanelUI = removePanelUI;
            UpdateUi();
        }

        public void OnToggle(bool isOn)
        {
            _isSelected = isOn;
            UpdateUi();
            var challengeInfo = new SelectedChallenge()
            {
                challengeId = _challengeId,
                packageId = _packageId
            };
            if (_isSelected)
            {
                _selectedCardsManager.AddChallenge(challengeInfo);
                return;
            }

            _selectedCardsManager.RemoveChallenge(_challengeId);
        }

        private async Task UpdateUi()
        {
            var spriteReference = _isSelected ? _model.SelectedSprite : _model.NotSelectedSprite;
            var sprite = await AddressableLoader.LoadSprite(spriteReference);
            _backImage.sprite = sprite;
            var colour = _isSelected ? _model.SelectedColour : _model.NotSelectedColour;
            _textTitle.color = colour;
            _textDescription.color = colour;
            _customToggle.Initlialise(_isSelected);
            await Task.Delay(100);
            StartCoroutine(UpdateSpaceRoutine());
        }

        public void OnDeleteClick()
        {
            _removePanelUI.Open(false,_challengeId);
        }
        IEnumerator UpdateSpaceRoutine()
        {
            yield return null;
            _verticalLayout.spacing = 25.0f;
        }
    }
}