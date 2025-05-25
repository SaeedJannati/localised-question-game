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

        public Package CreatePackage(string name)
        {
            var package = new Package
            {
                Id = Guid.NewGuid().ToString(),
                Name = name
            };
            _dataService.Connection.Insert(package);
            return package;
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

        public void DeletePackage(string id)
        {
            _dataService.Connection.Execute(@"DELETE FROM Package WHERE Id = ?", id);
        }

        
    }
}

