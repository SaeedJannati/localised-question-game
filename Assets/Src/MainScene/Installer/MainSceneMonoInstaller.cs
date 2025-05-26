using GreenTomato.General;
using Src.MainScene.CurrentSelectedCardsManagers;
using UnityEngine;
using Zenject;

public class MainSceneMonoInstaller : MonoInstaller
{
    [SerializeField] private CurrentSelectedCardsManager _currentSelectedCardsManager;
    [SerializeField] private AddPackageUI _addPackageUI;
    [SerializeField] private ChallengesMenu _challengesMenu;
    public override void InstallBindings()
    {
        Container.Bind<ICurrentSelectedCardsManager>().FromInstance(_currentSelectedCardsManager).AsSingle();
        Container.Bind<AddPackageUI>().FromInstance(_addPackageUI).AsSingle();
        Container.Bind<ChallengesMenu>().FromInstance(_challengesMenu).AsSingle();
    }
}