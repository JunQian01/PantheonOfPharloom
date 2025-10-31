using System.Collections;
using System.Linq;
using UnityEngine;

namespace PantheonOfPharloom
{
    public static class SpriteUtil
    {
        public static Texture2D ExtractRepeatingSpriteTexture(this Sprite sprite)
        {
            var src = sprite.texture.CopyTexture();
            var rect = sprite.textureRect;

            // use RGBA32 to avoid BC7/4x4 block restrictions
            var tex = new Texture2D((int)rect.width, (int)rect.height, TextureFormat.RGBA32, false);

            var pixels = src.GetPixels(
                (int)rect.x,
                (int)rect.y,
                (int)rect.width,
                (int)rect.height
            );

            tex.SetPixels(pixels);
            tex.Apply();

            tex.wrapMode = TextureWrapMode.Repeat;
            return tex;
        }

        public static Sprite ChainSprite;

        public static void InitializeSprites()
        {
            var sprites = Resources.FindObjectsOfTypeAll<Sprite>().GroupBy(x => x.name).Select(g => g.First()).ToDictionary(x => x.name, x => x);
            void CreateAndAssign(string name, ref Sprite sprite, bool copyTexture = true)
            {
                if (sprites.TryGetValue(name, out var val))
                {
                    if (copyTexture)
                    {
                        var tex = val.ExtractRepeatingSpriteTexture();
                        sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), val.pixelsPerUnit);
                        sprite.name = $"{name}_copy";
                        PopLogger.Log($"Created new sprite '{name}' with texture size {tex.width}x{tex.height} from original sprite '{val.name}' with texture size {val.texture.width}x{val.texture.height}");
                    }
                    else
                    {
                        sprite = val;
                        PopLogger.Log($"Assigned existing sprite '{name}' with texture size {sprite.texture.width}x{sprite.texture.height} from original sprite '{val.name}' with texture size {val.texture.width}x{val.texture.height}");
                    }
                }
                else
                {
                    PopLogger.LogError($"Sprite with name '{name}' not found in resources.");
                }
            }
            CreateAndAssign("elev_chain", ref ChainSprite);
        }
    }
}