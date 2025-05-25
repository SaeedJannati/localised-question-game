using System.Collections.Generic;
using System.Linq;
using Src.MainScene.CurrentSelectedCardsManager.Dto;
using UnityEngine;

namespace Src.MainScene.CurrentSelectedCardsManager
{
    public class CurrentSelectedCardsManager:MonoBehaviour, ICurrentSelectedCardsManager
    {
        [SerializeField] List<SelectedChallenge> _selectedChallenges = new List<SelectedChallenge>();
        public int GetCardsInPackageCount(string packageId)
        {
            return _selectedChallenges.Count(p => p.packageId == packageId);
        }
        public void AddChallenge(SelectedChallenge challenge)
        {
            _selectedChallenges.Add(challenge);
        }
        public void RemoveChallenge(SelectedChallenge challenge)
        {
             _selectedChallenges.Remove(challenge);
        }
        public bool HasChallenge(string challengeId)
        {
            return _selectedChallenges.Any(p => p.challengeId == challengeId );
        }
    }
}