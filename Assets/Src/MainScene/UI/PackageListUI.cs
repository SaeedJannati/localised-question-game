using System;
using System.Collections.Generic;
using GreenTomato.Data;
using GreenTomato.General;
using GreenTomato.LocalConfig;
using Src.MainScene.CurrentSelectedCardsManager;
using Src.Persistant.Repository;
using UnityEngine;
using Zenject;

namespace Src.MainScene.UI
{
    public class PackageListUI : MonoBehaviour
    {
        [SerializeField] PackageListModel _model;
        [SerializeField] private Transform _packageListParent;
        [SerializeField] private Transform _createNewPackageButton;
        [SerializeField] private List<PackageUI> _packageList;
        [Inject] private IPackageRepository _packageRepository;
        [Inject] private ILanguageRepository _languageRepository;
        [Inject] private AddressableLoader _addressableLoader;
        [Inject] ICurrentSelectedCardsManager _currentSelectedCardsManager;
        [Inject] AddPackageUI _addPackageUI;

        private void Start()
        {
            FillPackages();
            _addPackageUI.OnPackageAdded += OnNewPackageAdded;
        }
        public void OnAddPackageButtonClicked()
        {
            _addPackageUI.OnOpen();
        }
        private void OnDisable()
        {
            _addPackageUI.OnPackageAdded -= OnNewPackageAdded;
        }

        private void OnNewPackageAdded(string packageId)
        {
            FillPackages();
        }

        private void ClearPackages()
        {
            _packageList.ForEach(i => Destroy(i.gameObject));
            _packageList.Clear();
        }

        private async void FillPackages()
        {
            ClearPackages();
            var packageReference = await _addressableLoader.LoadAssetReference(_model.createPackageButtonReference);
            if (!packageReference.TryGetComponent(out PackageUI packageUI))
                return;
            var chosenLanguage = LocalConfigManager.LoadPlayerConfig().ChosenLanguage;
            var languageId = _languageRepository.GetLanguageIdByShortName(chosenLanguage);
            var packages = _packageRepository.GetAllPackages(languageId);
            foreach (var pack in packages)
            {
                var cardsCount = _packageRepository.GetChallengeCount(pack.Id);
                var selectedCardsCount = _currentSelectedCardsManager.GetCardsInPackageCount(pack.Id);
                var package = Instantiate(packageUI, _packageListParent);
                _packageList.Add(package);
                package.Initialise(pack.Name, selectedCardsCount, cardsCount, _addressableLoader, pack.Id);
                package.transform.SetAsFirstSibling();
            }
        }
    }
}