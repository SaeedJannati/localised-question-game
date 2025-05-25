using System;
using System.Collections.Generic;
using GreenTomato.General.Editor;
using GreenTomato.Localisation;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

namespace Src.MainScene.UI
{
    public class TextValueSetter : MonoBehaviour
    {
        private TMP_Text _text;
        [SerializeField] private bool _setAutomatically = true;
        [field: SerializeField,InspectorReadOnly] public string LocalisedString { get; private set; } = "";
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
            if (_text is null)
                if (!TryGetComponent(out _text))
                    return;
            LocalisedString = LocalisationManager.Get(_chosenKey);
            if (_setAutomatically)
                _text.text =LocalisedString;
        }
#if UNITY_EDITOR
        private void OnValidate()
        {
            SetText();
        }
#endif
    }
}