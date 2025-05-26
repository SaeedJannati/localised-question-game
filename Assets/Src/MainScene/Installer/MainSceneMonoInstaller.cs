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
    [SerializeField] private AddRandomChallengesUi _addRandomChallengesUi;
    [SerializeField] private RemovePanelUI _removePanelUI;
    public override void InstallBindings()
    {
        Container.Bind<ICurrentSelectedCardsManager>().FromInstance(_currentSelectedCardsManager).AsSingle();
        Container.Bind<AddPackageUI>().FromInstance(_addPackageUI).AsSingle();
        Container.Bind<ChallengesMenu>().FromInstance(_challengesMenu).AsSingle();
        Container.Bind<AddChallengeUI>().FromInstance(_addChallengeUI).AsSingle();
        Container.Bind<AddRandomChallengesUi>().FromInstance(_addRandomChallengesUi).AsSingle();
        Container.Bind<RemovePanelUI>().FromInstance(_removePanelUI).AsSingle();
    }
}