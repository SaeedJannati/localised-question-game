using System.Collections.Generic;

namespace GreenTomato.Data
{
    public interface IPackageRepository
    {
        Package CreatePackage(Package package);
        Package UpdatePackage(Package package);
        List<PackageDto> GetAllPackages(int languageId);
        PackageDto GetPackage(string id,int languageId);
        string GetRandomPackageId();
        void DeletePackage(string id);
        bool PackageExists(string id);
        void UpdateLocalisedPackage(PackageLocalisation packageLocalisation);
        int GetChallengeCount(string packageId);
        bool IsValidName(string name);
        void CreatePackageLocalisation(PackageLocalisation packageLocalisation);
    }
}