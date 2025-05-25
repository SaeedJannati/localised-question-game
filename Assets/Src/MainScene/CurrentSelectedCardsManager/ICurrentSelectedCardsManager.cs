using Src.MainScene.CurrentSelectedCardsManager.Dto;

namespace Src.MainScene.CurrentSelectedCardsManager
{
    public interface ICurrentSelectedCardsManager
    {
         void AddChallenge(SelectedChallenge challenge);
         void RemoveChallenge(SelectedChallenge challenge);
         bool HasChallenge(string challengeId);
         int GetCardsInPackageCount(string packageId);
    }
}