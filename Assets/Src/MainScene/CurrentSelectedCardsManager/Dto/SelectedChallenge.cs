using System;
using UnityEngine;

namespace Src.MainScene.CurrentSelectedCardsManager.Dto
{
    [Serializable]
    public class SelectedChallenge
    {
        [SerializeField] public string challengeId;
        [SerializeField] public string packageId;
    }
}