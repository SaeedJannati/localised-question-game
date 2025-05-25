using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Src.MainScene.UI
{
    public class PackageListModel: ScriptableObject
    {
        [field: SerializeField] public AssetReference createPackageButtonReference { get; private set; }
    }
}