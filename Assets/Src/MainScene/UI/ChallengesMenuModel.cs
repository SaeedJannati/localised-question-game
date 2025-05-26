using UnityEngine;
using UnityEngine.AddressableAssets;

namespace GreenTomato.General
{
    public class ChallengesMenuModel: ScriptableObject
    {
        [field:SerializeField] public AssetReference ChallengeUI { get;private set; }
    }
}