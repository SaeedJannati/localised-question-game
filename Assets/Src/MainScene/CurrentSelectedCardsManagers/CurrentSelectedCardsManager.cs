using System;
using System.Collections.Generic;
using System.Linq;
using GreenTomato.General;
using Src.MainScene.CurrentSelectedCardsManagers.Dto;
using UnityEngine;

namespace Src.MainScene.CurrentSelectedCardsManagers
{
    public class CurrentSelectedCardsManager : MonoBehaviour, ICurrentSelectedCardsManager
    {
        [SerializeField] List<SelectedChallenge> _selectedChallenges = new List<SelectedChallenge>();
        public Action<int> onSelectedCardCountChange { get; set; }

        public int GetCardsInPackageCount(string packageId)
        {
            return _selectedChallenges.Count(p => p.packageId == packageId);
        }

        public int GetCardsCount()
        {
            return _selectedChallenges.Count;
        }

        public void AddChallenge(SelectedChallenge challenge)
        {
            if(HasChallenge(challenge.challengeId))
                return;
            _selectedChallenges.Add(challenge);
            onSelectedCardCountChange?.Invoke(_selectedChallenges.Count);
        }

        public void RemoveChallenge(string challengeId)
        {
            var challenge = _selectedChallenges.FirstOrDefault(p => p.packageId == challengeId);
            _selectedChallenges.Remove(challenge);
            onSelectedCardCountChange?.Invoke(_selectedChallenges.Count);
        }

        public void RemovePackage(string packageId)
        {
            var challengesToRemove = _selectedChallenges.Where(p => p.packageId == packageId).Select(p=>p.challengeId).ToHashSet();
            _selectedChallenges.RemoveAll(p=>challengesToRemove.Contains(p.challengeId));
            onSelectedCardCountChange?.Invoke(_selectedChallenges.Count);
        }

        public bool HasChallenge(string challengeId)
        {
            return _selectedChallenges.Any(p => p.challengeId == challengeId);
        }
    }
}