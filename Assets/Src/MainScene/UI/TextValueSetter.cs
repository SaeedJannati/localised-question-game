using System;
using System.Collections.Generic;
using GreenTomato.Localisation;
using TMPro;
using UnityEngine;

namespace Src.MainScene.UI
{
    public class TextValueSetter : MonoBehaviour
    {
        private TMP_Text _text;
#if UNITY_EDITOR
        [Sirenix.OdinInspector.ValueDropdown(nameof(GetKeysDropdown))]
#endif
        [SerializeField]
        private string _chosenKey;
        public List<string> GetKeysDropdown()
        {
            return LocalisationManager.GetKeys();
        }

        private void Awake()
        {
            SetText();
        }

        private void SetText()
        {
            if(_text is null)
                if(!TryGetComponent(out _text))
                    return;
            _text.text = LocalisationManager.Get(_chosenKey);
        }
#if UNITY_EDITOR
        private void OnValidate()
        {
            
            SetText();
        }
#endif
    }
}