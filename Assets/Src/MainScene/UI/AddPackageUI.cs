using System;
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
  [Inject] private IPackageRepository _packageRepository;
  [Inject] private ILanguageRepository _languageRepository;
  const int minPackageNameLength = 3;
  const int maxPackageNameLength = 40;
  public Action<string> OnPackageAdded ;

  private void OnEnable()
  {
    _packageNameInputField.text=string.Empty;
    _addPackageButton.interactable = false;
  }

  public void OnTextFieldValueChanged(string value)
  {
    var isValid=_packageNameInputField.text.Length is <= maxPackageNameLength and >= minPackageNameLength;
    _addPackageButton.interactable = isValid;
  }
  public void OnAddClick()
  {
    var packageName = _packageNameInputField.text;
    if(!_packageRepository.IsValidName(packageName))
    {
      GtLogger.Log("Invalid package name",GtLogger.Colours.lightRed);
      return;
    }
    var package= new Package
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
    OnClose();
  }

  public void OnClose()
  {
    gameObject.SetActive(false);
  }

  public void OnOpen()
  {
    gameObject.SetActive(true);
  }
}
