using System.Collections.Generic;
using GreenTomato.Data;

namespace Src.Persistant.Data
{
    public interface IChallengeRepository
    {
        List<ChallengeDto> GetChallengesByPackageId(string packageId, int languageId);
        List<ChallengeDto> GetChallengesWithLikeFilter(int languageId, string packageId, string filter);
        List<ChallengeDto> GetRandomChallengesFromPackage(string packageId, int languageId, int count);
        void CreateChallenge(Challenge challenge);
        ChallengeDto GetChallengeById(string challengeId, int languageId);
        void UpdateChallenge(Challenge challenge);
        void DeleteChallenge(string challengeId);
        void UpdateLocalisedChallenge(ChallengeLocalisation challengeLocalisation);
        void CreateChallengeLocalisation(ChallengeLocalisation challengeLocalisation);
        void AddChallengeLocalisation(ChallengeLocalisation challengeLocalisations);
    }
}