using Src.MainScene.CurrentSelectedCardsManager;
using UnityEngine;
using Zenject;

public class MainSceneMonoInstaller : MonoInstaller
{
    [SerializeField] private CurrentSelectedCardsManager _currentSelectedCardsManager;
    public override void InstallBindings()
    {
        Container.Bind<ICurrentSelectedCardsManager>().FromInstance(_currentSelectedCardsManager).AsSingle();
    }
}