using GreenTomato.Data;
using GreenTomato.General;
using Src.Persistant.Data;
using Src.Persistant.Repository;
using UnityEngine;
using Zenject;

public class ProjectContextMonoInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.BindInterfacesAndSelfTo<AddressableLoader>().AsSingle();
        Container.BindInterfacesAndSelfTo<SceneLoader>().AsSingle();
        Container.Bind<DataService>().AsSingle();
        Container.Bind<IChallengeRepository>().To<ChallengeRepository>().AsSingle();
        Container.Bind<IPackageRepository>().To<PackageRepository>().AsSingle();
        Container.Bind<ILanguageRepository>().To<LanguageRepository>().AsSingle();
    }
}