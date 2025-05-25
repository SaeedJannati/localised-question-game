using GreenTomato.Data;
using Src.Persistant.Data;
using UnityEngine;
using Zenject;

public class ProjectContextMonoInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<DataService>().AsSingle();
        Container.Bind<IChallengeRepository>().To<ChallengeRepository>().AsSingle();
        Container.Bind<IPackageRepository>().To<PackageRepository>().AsSingle();
    }
}