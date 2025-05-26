using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Src.MainScene.UI
{
    public class ChallengeUiModel: ScriptableObject
    {
        [field:SerializeField] public AssetReferenceSprite SelectedSprite { get;private set; }
        [field:SerializeField] public AssetReferenceSprite NotSelectedSprite { get;private set; }
        [field:SerializeField] public Color SelectedColour { get;private set; }=Color.white;
        [field:SerializeField] public Color NotSelectedColour { get;private set; }=Color.black;
        
        
    }
}