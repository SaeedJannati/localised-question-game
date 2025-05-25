using Src.MainScene.CurrentSelectedCardsManager;
using UnityEngine;
using Zenject;

public class MainSceneMonoInstaller : MonoInstaller
{
    [SerializeField] private CurrentSelectedCardsManager _currentSelectedCardsManager;
    [SerializeField] private AddPackageUI _addPackageUI;
    public override void InstallBindings()
    {
        Container.Bind<ICurrentSelectedCardsManager>().FromInstance(_currentSelectedCardsManager).AsSingle();
        Container.Bind<AddPackageUI>().FromInstance(_addPackageUI).AsSingle();
    }
}