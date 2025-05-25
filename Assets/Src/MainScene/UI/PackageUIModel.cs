using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Src.MainScene.UI
{
    public class PackageUIModel: ScriptableObject
    {
        [SerializeField] public AssetReferenceSprite someCardsSelectedSprite;
        [SerializeField] public AssetReferenceSprite noCardsSelectedSprite;
        [SerializeField] public AssetReferenceSprite someCardsSelectedCheckSprite;
        [SerializeField] public AssetReferenceSprite noCardsSelectedCheckSprite;
        [SerializeField] public Color someCardsSelectedTextColour = Color.white;
        [SerializeField] public Color noCardsSelectedTextColour = Color.white;
    }
}