using System.Collections.Generic;
using System.Linq;
using GreenTomato.Data;
using GreenTomato.General;
using UnityEngine;

namespace Src.Persistant.Data
{
    public class ChallengeRepository : IChallengeRepository
    {
        private readonly DataService _dataService;
        private readonly IPackageRepository _packageRepository;

        public ChallengeRepository(DataService dataService, IPackageRepository packageRepository)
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
                @"select c.Id Id,p.id PackageId, c.Name Name,cl.LocalisedName  LocalisedName,cl.LocalisedDescription LocalisedDescription
                    from Challenge c
                     join Package p on c.PackageId=p.Id
                       left join  ChallengeLocalisation cl on c.Id = cl.ChallengeId
                      where PackageId=? and  LanguageId=?;", packageId, languageId);
            return challenges;
        }

        public List<ChallengeDto> GetChallengesWithLikeFilter(int languageId, string packageId, string filter)
        {
            if (!_packageRepository.PackageExists(packageId))
            {
                GtLogger.Log("Package ID is null or empty. Cannot retrieve challenges.", Color.red);
                return new List<ChallengeDto>();
            }

            var challenges = _dataService.Connection.Query<ChallengeDto>(
                @"select c.Id Id,p.id PackageId, c.Name Name,cl.LocalisedName  LocalisedName,cl.LocalisedDescription LocalisedDescription
                        from Challenge c
                         join Package p on c.PackageId=p.Id
                        left    join  ChallengeLocalisation cl on c.Id = cl.ChallengeId
                          where PackageId=? and  LanguageId=? and LocalisedDescription like ?;"
                , packageId, languageId, $"%{filter}%");
            return challenges;
        }

        public List<ChallengeDto> GetRandomChallengesFromPackage(string packageId, int languageId, int count)
        {
            if (!_packageRepository.PackageExists(packageId))
            {
                GtLogger.Log("Package ID is null or empty. Cannot retrieve challenges.", Color.red);
                return new List<ChallengeDto>();
            }

            var challenges = _dataService.Connection.Query<ChallengeDto>(
                @"select c.Id Id,p.id PackageId, c.Name Name,cl.LocalisedName  LocalisedName,cl.LocalisedDescription LocalisedDescription
                        from Challenge c
                        join Package p on c.PackageId = p.Id
                        left join ChallengeLocalisation cl on c.Id = cl.ChallengeId
                        where c.PackageId = ?
                        and cl.LanguageId = ?
                        order by random()
                        limit ?;", packageId, languageId, count);
            return challenges;
        }


        public void CreateChallenge(Challenge challenge)
        {
            const string sql = @"INSERT INTO Challenge (Id, PackageId, Name) VALUES (?, ?, ?);";
            _dataService.Connection.Execute(sql, challenge.Id, challenge.PackageId, challenge.Name);
        }


        public ChallengeDto GetChallengeById(string challengeId, int languageId)
        {
            const string sql =
                @"select c.Id Id, p.id PackageId, c.Name Name, cl.LocalisedName LocalisedName, cl.LocalisedDescription LocalisedDescription
                                from Challenge c
                                join Package p on c.PackageId = p.Id
                                 left join ChallengeLocalisation cl on c.Id = cl.ChallengeId
                                where c.Id = ? and cl.LanguageId = ?;";
            return _dataService.Connection.Query<ChallengeDto>(sql, challengeId, languageId).FirstOrDefault();
        }


        public void UpdateChallenge(Challenge challenge)
        {
            const string sql = @"UPDATE Challenge SET PackageId = ?, Name = ? WHERE Id = ?;";
            _dataService.Connection.Execute(sql, challenge.PackageId, challenge.Name, challenge.Id);
        }


        public void DeleteChallenge(string challengeId)
        {
            const string sql = @"DELETE FROM Challenge WHERE Id = ?;";
            _dataService.Connection.Execute(sql, challengeId);
        }

        public void UpdateLocalisedChallenge(ChallengeLocalisation challengeLocalisation)
        {
            _dataService.Connection.Update(challengeLocalisation);
        }

        public void CreateChallengeLocalisation(ChallengeLocalisation challengeLocalisation)
        {
            if (challengeLocalisation == null)
            {
                GtLogger.Log("Challenge localisation is null. Cannot create.", Color.red);
                return;
            }

            if (string.IsNullOrEmpty(challengeLocalisation.ChallengeId) || challengeLocalisation.LanguageId <= 0)
            {
                GtLogger.Log("Challenge ID or Language ID is invalid. Cannot create.", Color.red);
                return;
            }

            _dataService.Connection.Execute(
                @"INSERT INTO ChallengeLocalisation (ChallengeId, LanguageId, LocalisedName, LocalisedDescription) 
                  VALUES (?, ?, ?, ?);",
                challengeLocalisation.ChallengeId,
                challengeLocalisation.LanguageId,
                challengeLocalisation.LocalisedName,
                challengeLocalisation.LocalisedDescription);
        }
        public   void AddChallengeLocalisation(ChallengeLocalisation challengeLocalisations)
        {
            _dataService.Connection.Execute(
                "INSERT INTO ChallengeLocalisation (ChallengeId, LanguageId, LocalisedName, LocalisedDescription) VALUES (?, ?, ?, ?)",
                challengeLocalisations.ChallengeId, challengeLocalisations.LanguageId, challengeLocalisations.LocalisedName, challengeLocalisations.LocalisedDescription
            );
        
        }
    }
}