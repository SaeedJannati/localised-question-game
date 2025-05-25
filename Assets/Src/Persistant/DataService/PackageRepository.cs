using System;
using System.Collections.Generic;
using System.Linq;
using GreenTomato.General;
using UnityEngine;

namespace GreenTomato.Data
{
    public class PackageRepository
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
            return _dataService.Connection.Query<PackageDto>(@"select p.Id Id,p.Name Name,pl.LocalisedName LocalisedName, pl.LocalisedDescription LocalisedDescription
                                        from Package p
                                        left join PackageLocalisation pl on p.id = pl.packageId
                                        left join Language l on pl.LanguageId=l.Id
                                        where l.Id=?
                                        order by p.Name;", languageId).ToList();
        }
        public PackageDto GetPackage(string id,int languageId)
        {
            if (string.IsNullOrEmpty(id))
            {
                GtLogger.Log("Package ID is null or empty. Cannot retrieve package.", Color.red);
                return null;
            }

            return _dataService.Connection.Query<PackageDto>(@"select p.Id PackagId,p.Name Name,pl.LocalisedName LocalisedName, pl.LocalisedDescription LocalisedDescription
                                        from Package p
                                        left join PackageLocalisation pl on p.id = pl.packageId
                                        left join Language l on pl.LanguageId=l.Id
                                        where l.Id=?
                                        where p.Id=?
                                        limit 1;",languageId, id).FirstOrDefault();
        }

        public void DeletePackage(string id)
        {
            _dataService.Connection.Execute(@"DELETE FROM Package WHERE Id = ?", id);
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
        
    }
}

