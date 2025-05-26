using System;
using System.Collections.Generic;
using System.Linq;
using GreenTomato.General;
using UnityEngine;

namespace GreenTomato.Data
{
    public class PackageRepository : IPackageRepository
    {
        private readonly DataService _dataService;

        public PackageRepository(DataService dataService)
        {
            _dataService = dataService;
        }

        public Package CreatePackage(Package package)
        {
            _dataService.Connection.Insert(package);
            return package;
        }

        public Package UpdatePackage(Package package)
        {
            if (!package.Id.Equals(package.Name))
            {
                GtLogger.Log("Package ID is null or empty. Cannot update package.", Color.red);
                return package;
            }

            _dataService.Connection.Update(package);
            return package;
        }

        public List<PackageDto> GetAllPackages(int languageId)
        {
            return _dataService.Connection.Query<PackageDto>(
                @"select p.Id Id,p.Name Name,pl.LocalisedName LocalisedName, pl.LocalisedDescription LocalisedDescription
                                        from Package p
                                        left join PackageLocalisation pl on p.id = pl.packageId
                                        left join Language l on pl.LanguageId=l.Id
                                        where l.Id=?
                                        order by p.Name;", languageId).ToList();
        }

        public PackageDto GetPackage(string id, int languageId)
        {
            if (string.IsNullOrEmpty(id))
            {
                GtLogger.Log("Package ID is null or empty. Cannot retrieve package.", Color.red);
                return null;
            }

            return _dataService.Connection.Query<PackageDto>(
                @"select p.Id PackagId,p.Name Name,pl.LocalisedName LocalisedName, pl.LocalisedDescription LocalisedDescription
                                        from Package p
                                        left join PackageLocalisation pl on p.id = pl.packageId
                                        left join Language l on pl.LanguageId=l.Id
                                        where l.Id=?
                                        and p.Id=?
                                        limit 1;", languageId, id).FirstOrDefault();
        }

        public string GetRandomPackageId()
        {
            return _dataService.Connection.ExecuteScalar<string>(
                "SELECT Id FROM Package WHERE Name = 'Random Package' LIMIT 1;");
        }

        public void DeletePackage(string id)
        {
            GtLogger.Log($"Id:{id}");
            var rowsAffected = _dataService.Connection.Execute(@"DELETE FROM Package WHERE Id = ?", id);
            GtLogger.Log($"Rows affected: {rowsAffected}", Color.green);
        }

        public bool PackageExists(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                GtLogger.Log("Package ID is null or empty. Cannot check existence.", Color.red);
                return false;
            }

            return _dataService.Connection.ExecuteScalar<int>("SELECT COUNT(*) FROM Package WHERE Id = ?", id) > 0;
        }

        public void UpdateLocalisedPackage(PackageLocalisation packageLocalisation)
        {
            if (packageLocalisation == null)
            {
                GtLogger.Log("Package localisation is null. Cannot upsert.", Color.red);
                return;
            }

            if (string.IsNullOrEmpty(packageLocalisation.PackageId) || packageLocalisation.LanguageId <= 0)
            {
                GtLogger.Log("Package ID or Language ID is invalid. Cannot upsert.", Color.red);
                return;
            }

            _dataService.Connection.Update(packageLocalisation);
        }

        public void CreatePackageLocalisation(PackageLocalisation packageLocalisation)
        {
            if (packageLocalisation == null)
            {
                GtLogger.Log("Package localisation is null. Cannot create.", Color.red);
                return;
            }

            if (string.IsNullOrEmpty(packageLocalisation.PackageId) || packageLocalisation.LanguageId <= 0)
            {
                GtLogger.Log("Package ID or Language ID is invalid. Cannot create.", Color.red);
                return;
            }

            _dataService.Connection.Execute(
                @"INSERT INTO PackageLocalisation (PackageId, LanguageId, LocalisedName, LocalisedDescription) 
                                    VALUES (?, ?, ?, ?);",
                packageLocalisation.PackageId,
                packageLocalisation.LanguageId,
                packageLocalisation.LocalisedName,
                packageLocalisation.LocalisedDescription);
        }

        public int GetChallengeCount(string packageId)
        {
            if (string.IsNullOrEmpty(packageId))
            {
                GtLogger.Log("Package ID is null or empty. Cannot get challenge count.", Color.red);
                return 0;
            }

            return _dataService.Connection.ExecuteScalar<int>(@"SELECT COUNT(*) FROM Challenge WHERE PackageId = ?",
                packageId);
        }

        public bool IsValidName(string name)
        {
            return !_dataService.Connection.ExecuteScalar<bool>("SELECT EXISTS(SELECT 1 FROM Package WHERE Name = ?)",
                name);
        }
    }
}