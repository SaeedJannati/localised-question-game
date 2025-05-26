using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace GreenTomato.General
{
    public class AddressableLoader:IDisposable
    {
        public async Task<GameObject> LoadAssetReference(AssetReference reference)
        {
            var oprtn =Addressables.LoadAssetAsync<GameObject>(reference);
            while (!oprtn.IsDone)
            {
                await Task.Yield();
            }

            if (oprtn.Result == default)
                throw new Exception("GameObject is null");
            var output = oprtn.Result;
            return output;
        }

        public static async Task<Sprite> LoadSprite(AssetReferenceSprite reference)
        {
            var oprtn = Addressables.LoadAssetAsync<Sprite>(reference);
            while (!oprtn.IsDone)
            {
                await Task.Yield();
            }

            if (oprtn.Result == default)
                throw new Exception("Sprite is null");
            var output = oprtn.Result;
            return output;
        }

        public void Dispose()
        {
          GC.SuppressFinalize(this);
        }
    }
}