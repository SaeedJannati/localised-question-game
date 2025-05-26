using System;
using System.Threading.Tasks;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace GreenTomato.General
{
    public class CustomToggle : MonoBehaviour
    {
        [SerializeField, InlineEditor] private ToggleModel _model;
        [SerializeField] private Image _backImage;
        [SerializeField] private RectTransform _offKnobPos;
        [SerializeField] private RectTransform _onKnobPos;
        [SerializeField] private RectTransform _knob;
        [SerializeField] bool _isOn = false;
        public Action<bool> OnToggle;

        public void Initlialise(bool isOn)
        {
            _isOn = isOn;
            UpdateToggle(false);
        }

        public void OnClick()
        {
            _isOn = !_isOn;
            UpdateToggle();
        }

        private async void UpdateToggle(bool withAnimation = true)
        {
            var spriteReference = _isOn ? _model.OnSprite : _model.OffSprite;
            var sprite = await AddressableLoader.LoadSprite(spriteReference);
            _backImage.sprite = sprite;
            var destPos = _isOn ? _onKnobPos.position : _offKnobPos.position;
            if (withAnimation)
            {
                _knob.DOMoveX(destPos.x, .1f).SetEase(Ease.InOutSine);
                await Task.Delay(100);
                OnToggle?.Invoke(_isOn);
            }

            var x = destPos.x;
            destPos = _knob.position;
            destPos.x = x;
            _knob.position = destPos;
        }
    }
}