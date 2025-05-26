using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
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
    [SerializeField] CanvasGroup _canvasGroup;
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

    public async void OnCloseClick()
    {
         await Fade(false);
        gameObject.SetActive(false);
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

    public async void Open()
    {
       gameObject.SetActive(true);
       await Fade(true);
    }
}