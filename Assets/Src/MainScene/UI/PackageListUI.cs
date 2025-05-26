using System;
using System.Collections.Generic;
using System.Linq;
using GreenTomato.Data;
using GreenTomato.General;
using GreenTomato.LocalConfig;
using Src.MainScene.CurrentSelectedCardsManagers;
using Src.Persistant.Repository;
using UnityEngine;
using Zenject;

namespace Src.MainScene.UI
{
    public class PackageListUI : MonoBehaviour
    {
        [SerializeField]private PackageListModel _model;
        [SerializeField] private Transform _packageListParent;
        [SerializeField] private Transform _createNewPackageButton;
        [SerializeField] private List<PackageUI> _packageList;
        [Inject]private ChallengesMenu _challengesMenu;
        [Inject] private IPackageRepository _packageRepository;
        [Inject] private ILanguageRepository _languageRepository;
        [Inject] private AddressableLoader _addressableLoader;
        [Inject]private ICurrentSelectedCardsManager _currentSelectedCardsManager;
        [Inject]private AddPackageUI _addPackageUI;
        [Inject] private RemovePanelUI _removePanelUI;
        private void Start()
        {
            FillPackages();
            _addPackageUI.OnPackageAdded += OnNewPackageAdded;
            _challengesMenu.OnClose+=OnChallengesMenuClosed;
            _removePanelUI.OnRemove += OnRemovePanelRemove;
        }
        public void OnAddPackageButtonClicked()
        {
            _addPackageUI.Open();
        }
        private void OnDisable()
        {
            _addPackageUI.OnPackageAdded -= OnNewPackageAdded;
            _challengesMenu.OnClose-=OnChallengesMenuClosed;
            _removePanelUI.OnRemove -= OnRemovePanelRemove;
        }

        private void OnRemovePanelRemove((bool isPackge, string id) info)
        {
            if(!info.isPackge)
                return;
            FillPackages();
        }

        private void OnChallengesMenuClosed()
        {
            FillPackages();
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
            var randomPackageId= _packageRepository.GetRandomPackageId();
            var packages = _packageRepository.GetAllPackages(languageId).Where(p=>p.Id!=randomPackageId).ToList();
            foreach (var pack in packages)
            {
                var cardsCount = _packageRepository.GetChallengeCount(pack.Id);
                var selectedCardsCount = _currentSelectedCardsManager.GetCardsInPackageCount(pack.Id);
                var package = Instantiate(packageUI, _packageListParent);
                _packageList.Add(package);
                package.Initialise(pack.Name, selectedCardsCount, cardsCount, pack.Id,this,_removePanelUI);
                package.transform.SetAsFirstSibling();
            }
        }

        public void OnPackageClicked(string packageId)
        {
            _challengesMenu.Open(packageId);
        }
    }
}