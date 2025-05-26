using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace GreenTomato.General
{
    public class ToggleModel : ScriptableObject
    {
   [field:SerializeField] public AssetReferenceSprite OffSprite { get; set; }
   [field:SerializeField] public AssetReferenceSprite OnSprite { get; set; }
    }
}

