using System;
using Src.MainScene.CurrentSelectedCardsManagers.Dto;

namespace Src.MainScene.CurrentSelectedCardsManagers
{
    public interface ICurrentSelectedCardsManager
    {
        public int GetCardsCount();
         void AddChallenge(SelectedChallenge challenge);
         void RemoveChallenge(string challengeId);
         void RemovePackage(string packageId);
         bool HasChallenge(string challengeId);
         int GetCardsInPackageCount(string packageId);
         public Action<int> onSelectedCardCountChange { get; set; }
    }
}