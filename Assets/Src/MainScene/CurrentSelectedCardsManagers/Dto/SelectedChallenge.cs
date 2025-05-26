using System;
using UnityEngine;

namespace Src.MainScene.CurrentSelectedCardsManagers.Dto
{
    [Serializable]
    public class SelectedChallenge : IEquatable<SelectedChallenge>
    {
        [SerializeField] public string challengeId;
        [SerializeField] public string packageId;

        public bool Equals(SelectedChallenge other)
        {
            return challengeId == other.challengeId && packageId == other.packageId;
        }

        public override bool Equals(object obj)
        {
            return obj is SelectedChallenge other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(challengeId, packageId);
        }
    }
}