using System.Collections.Generic;
using GreenTomato.Data;
using GreenTomato.General;
using UnityEngine;

namespace Src.Persistant.Data
{
    public class ChallengeRepository
    {
        private readonly DataService _dataService;
        private readonly PackageRepository _packageRepository;

        public ChallengeRepository(DataService dataService, PackageRepository packageRepository)
        {
            _dataService = dataService;
            _packageRepository = packageRepository;
        }
        public List<ChallengeDto> GetChallengesByPackageId(string packageId, int languageId)
        {
            if (!_packageRepository.PackageExists(packageId))
            {
                GtLogger.Log("Package ID is null or empty. Cannot retrieve challenges.", Color.red);
                return new List<ChallengeDto>();
            }

            var challenges = _dataService.Connection.Query<ChallengeDto>(
                @"SELECT c.Id, c.PackageId, c.Name, l.Name AS LocalisedName, l.Description AS LocalisedDescription )
               FROM Challenge c 
                JOIN Language l ON l.Id = ? 
                WHERE c.PackageId = ?", languageId, packageId);
            return challenges;
        }
        public List<ChallengeDto> GetChallengesWithLikeFilter(int languageId,string packageId, string filter)
        {
            if (!_packageRepository.PackageExists(packageId))
            {
                GtLogger.Log("Package ID is null or empty. Cannot retrieve challenges.", Color.red);
                return new List<ChallengeDto>();
            }

            var challenges = _dataService.Connection.Query<ChallengeDto>(
                @"SELECT c.Id, c.PackageId, c.Name, l.Name AS LocalisedName, l.Description AS LocalisedDescription 
                FROM Challenge c 
                JOIN Language l ON l.Id = ? 
                WHERE c.PackageId = ? AND ( l.Description LIKE ?)",
                languageId, packageId, $"%{filter}%");
            return challenges;
        }
    }
}