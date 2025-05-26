using GreenTomato.General;
using Src.MainScene.CurrentSelectedCardsManagers;
using Src.MainScene.UI;
using UnityEngine;
using Zenject;

public class MainSceneMonoInstaller : MonoInstaller
{
    [SerializeField] private CurrentSelectedCardsManager _currentSelectedCardsManager;
    [SerializeField] private AddPackageUI _addPackageUI;
    [SerializeField] private ChallengesMenu _challengesMenu;
    [SerializeField] private AddChallengeUI _addChallengeUI;
    public override void InstallBindings()
    {
        Container.Bind<ICurrentSelectedCardsManager>().FromInstance(_currentSelectedCardsManager).AsSingle();
        Container.Bind<AddPackageUI>().FromInstance(_addPackageUI).AsSingle();
        Container.Bind<ChallengesMenu>().FromInstance(_challengesMenu).AsSingle();
        Container.Bind<AddChallengeUI>().FromInstance(_addChallengeUI).AsSingle();
    }
}