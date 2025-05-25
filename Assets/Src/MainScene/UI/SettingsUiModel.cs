using UnityEngine;

namespace Src.MainScene.UI
{
    public class SettingsUiModel:ScriptableObject
    {
        [SerializeField] public Color _selectedColor;
        [SerializeField] public Color _defaultColor;
    }
}