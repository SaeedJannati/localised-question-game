using System;
using System.Collections;
using System.Collections.Generic;
using GreenTomato.General;
using GreenTomato.LocalConfig;
using GreenTomato.Localisation;
using Src.MainScene.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class SettingsUI : MonoBehaviour
{
    [SerializeField] private SettingsUiModel _model;
    [SerializeField] Button _buttonEnglish;
    [SerializeField] Button _buttonRussian;
    [SerializeField] TMP_Text _textEnglish;
    [SerializeField] TMP_Text _textRussian;
    [Inject] SceneLoader _sceneLoader;

    private void OnEnable()
    {
        var chosenLanguage = LocalConfigManager.LoadPlayerConfig().ChosenLanguage;
        bool isEnglish = chosenLanguage == "en";
        _textEnglish.color = isEnglish ? _model._selectedColor : _model._defaultColor;
        _buttonEnglish.interactable = !isEnglish;
        _textRussian.color = isEnglish ? _model._defaultColor : _model._selectedColor;
        _buttonRussian.interactable = isEnglish;
    }

    public void OnLanguageClick()
    {
        var prefs = LocalConfigManager.LoadPlayerConfig();
        prefs.ChosenLanguage = prefs.ChosenLanguage == "en" ? "ru" : "en";
        LocalConfigManager.SavePlayerConfig(prefs);
        LocalisationManager.GetKeys(true);
        _sceneLoader.ReloadCurrentScene();
    }

    public void OnCloseClick()
    {
        gameObject.SetActive(false);
    }
}