using System;
using System.Threading.Tasks;
using DG.Tweening;
using GreenTomato.Data;
using GreenTomato.General;
using GreenTomato.LocalConfig;
using Src.Persistant.Repository;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class AddPackageUI : MonoBehaviour
{
    [SerializeField] TMP_InputField _packageNameInputField;
    [SerializeField] Button _addPackageButton;
    [SerializeField] CanvasGroup _canvasGroup;
    [Inject] private IPackageRepository _packageRepository;
    [Inject] private ILanguageRepository _languageRepository;
    const int minPackageNameLength = 3;
    const int maxPackageNameLength = 40;
    public Action<string> OnPackageAdded;

    private void OnEnable()
    {
        _packageNameInputField.text = string.Empty;
        _addPackageButton.interactable = false;
    }

    public void OnTextFieldValueChanged(string value)
    {
        var isValid = _packageNameInputField.text.Length is <= maxPackageNameLength and >= minPackageNameLength;
        _addPackageButton.interactable = isValid;
    }

    public void OnAddClick()
    {
        var packageName = _packageNameInputField.text;
        if (!_packageRepository.IsValidName(packageName))
        {
            GtLogger.Log("Invalid package name", GtLogger.Colours.lightRed);
            return;
        }

        var package = new Package
        {
            Name = packageName
        };
        _packageRepository.CreatePackage(package);
        var chosenLanguage = LocalConfigManager.LoadPlayerConfig().ChosenLanguage;
        var languageId = _languageRepository.GetLanguageIdByShortName(chosenLanguage);
        var localisedPackage = new PackageLocalisation
        {
            PackageId = package.Id,
            LocalisedName = packageName,
            LocalisedDescription = packageName,
            LanguageId = languageId
        };
        _packageRepository.CreatePackageLocalisation(localisedPackage);
        OnPackageAdded?.Invoke(package.Id);
        Close();
    }

    public async void Close()
    {
        await Fade(false);
        gameObject.SetActive(false);
    }

    public async void Open()
    {
        gameObject.SetActive(true);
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