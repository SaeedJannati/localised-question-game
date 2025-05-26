using System;
using Src.MainScene.CurrentSelectedCardsManagers.Dto;

namespace Src.MainScene.CurrentSelectedCardsManagers
{
    public interface ICurrentSelectedCardsManager
    {
         void AddChallenge(SelectedChallenge challenge);
         void RemoveChallenge(SelectedChallenge challenge);
         bool HasChallenge(string challengeId);
         int GetCardsInPackageCount(string packageId);
         public Action<int> onSelectedCardCountChange { get; set; }
    }
}