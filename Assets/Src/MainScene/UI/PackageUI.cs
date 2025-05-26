using System.Collections.Generic;
using GreenTomato.General;
using GreenTomato.Localisation;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;

namespace Src.MainScene.UI
{
    public class PackageUI : MonoBehaviour
    {
        [InlineEditor, SerializeField] private PackageUIModel _model;
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private TMP_Text _cardCountText;
        [SerializeField] private string _packageId;
        [SerializeField] Image _backGroundImage;
        [SerializeField] Image _checkImage;
        private RemovePanelUI _removePanelUI;
        private PackageListUI _packageListUI;
#if UNITY_EDITOR
        [ValueDropdown(nameof(GetKeysDropdown))]
#endif
        [SerializeField]
        private string _noCardsChosenKey;
#if UNITY_EDITOR
        [Sirenix.OdinInspector.ValueDropdown(nameof(GetKeysDropdown))]
#endif
        [SerializeField]
        private string _someCardsChosenKey;

        private AddressableLoader _addressableLoader;

        public async void Initialise(string name, int chosenCardsCount, int cardsCount, string packageId,
            PackageListUI packageListUI, RemovePanelUI removePanelUI)
        {
            _removePanelUI = removePanelUI;
            _packageListUI = packageListUI;
            _packageId = packageId;
            var cardsInfoStr = "";
            AssetReferenceSprite spriteReference;
            AssetReferenceSprite spriteCheckReference;
            Color textColour;
            if (chosenCardsCount > 0)
            {
                cardsInfoStr = string.Format(_someCardsChosenKey, cardsCount, chosenCardsCount);
                spriteReference = _model.someCardsSelectedSprite;
                spriteCheckReference = _model.someCardsSelectedCheckSprite;
                textColour = _model.someCardsSelectedTextColour;
            }
            else
            {
                cardsInfoStr = string.Format(_noCardsChosenKey, cardsCount);
                spriteReference = _model.noCardsSelectedSprite;
                spriteCheckReference = _model.noCardsSelectedCheckSprite;
                textColour = _model.noCardsSelectedTextColour;
            }

            _nameText.text = name;
            _nameText.color = textColour;
            _cardCountText.text = cardsInfoStr;
            _cardCountText.color = textColour;
            var sprite = await AddressableLoader.LoadSprite(spriteReference);
            _backGroundImage.sprite = sprite;
            _backGroundImage.preserveAspect = true;
            var checkSprite = await AddressableLoader.LoadSprite(spriteCheckReference);
            _checkImage.sprite = checkSprite;
            _checkImage.preserveAspect = true;
        }

        public List<string> GetKeysDropdown()
        {
            return LocalisationManager.GetKeys();
        }

        public void OnDeleteClick()
        {
            _removePanelUI.Open(true, _packageId);
        }
        public void OnClick()
        {
            _packageListUI.OnPackageClicked(_packageId);
        }
    }
}