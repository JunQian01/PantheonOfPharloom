using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace PantheonOfPharloom
{
    internal class SpriteUtil
    {
        public static Texture2D ExtractTextureFromSprite(Sprite sprite)
        {
            (int width, int height) testSpriteRect = (sprite.texture.width, sprite.texture.height);
            List<Vector2Int> texUVs = new List<Vector2Int>();
            List<(Vector2Int, Vector2Int, Vector2Int)> triangles = new List<(Vector2Int, Vector2Int, Vector2Int)>();
            int i;
            bool[][] contents;
            float triangleArea;
            float pab, pbc, pac;
            Vector2Int p;
            int x, y;
            int minX, maxX, minY, maxY;
            int width, height;
            Texture2D origTex, outTex;

            foreach (Vector2 item in sprite.uv)
                texUVs.Add(new Vector2Int(Mathf.RoundToInt(item.x * (testSpriteRect.width - 1)), Mathf.RoundToInt(item.y * (testSpriteRect.height - 1))));
            for (i = 0; i < sprite.triangles.Length; i += 3)
                triangles.Add((texUVs[sprite.triangles[i]], texUVs[sprite.triangles[i + 1]], texUVs[sprite.triangles[i + 2]]));
            //DebugLog("UVs:");
            //foreach (var uv in texUVs)
            //    DebugLog($"\t({uv.x}, {uv.y})");
            //DebugLog("Triangles:");
            //foreach (var uv in triangles)
            //    DebugLog($"\t({uv.Item1.x}, {uv.Item1.y}), ({uv.Item2.x}, {uv.Item2.y}), ({uv.Item3.x}, {uv.Item3.y})");

            minX = texUVs.Select(uv => uv.x).ToList().Min();
            maxX = texUVs.Select(uv => uv.x).ToList().Max();
            minY = texUVs.Select(uv => uv.y).ToList().Min();
            maxY = texUVs.Select(uv => uv.y).ToList().Max();
            width = maxX - minX + 1;
            height = maxY - minY + 1;

            #region Make bool array of important contents

            contents = new bool[height][];
            for (i = 0; i < contents.Length; i++)
                contents[i] = new bool[width];
            foreach (var item in triangles)
            {
                triangleArea = CalcTriangleArea(item.Item1, item.Item2, item.Item3);
                for (x = 0; x < width; x++)
                {
                    for (y = 0; y < height; y++)
                    {
                        p = new Vector2Int(x + minX, y + minY);
                        pab = CalcTriangleArea(item.Item1, item.Item2, p);
                        pbc = CalcTriangleArea(p, item.Item2, item.Item3);
                        pac = CalcTriangleArea(item.Item1, p, item.Item3);
                        if (Math.Abs((pab + pbc + pac) - triangleArea) < 0.001f)
                            contents[y][x] = true;
                    }
                }
            }

            #endregion

            origTex = MakeTextureReadable(sprite.texture);
            outTex = new Texture2D(width, height);

            for (x = 0; x < width; x++)
            {
                for (y = 0; y < height; y++)
                {
                    if (!contents[y][x])
                        outTex.SetPixel(x, y, new Color(0, 0, 0, 0));
                    else
                        outTex.SetPixel(x, y, origTex.GetPixel(minX + x, minY + y));
                }
            }
            outTex.Apply();

            Texture2D.DestroyImmediate(origTex);

            return RotateTextureFromSprite(outTex, sprite);
        }

        private static Texture2D RotateTextureFromSprite(Texture2D tex, Sprite sprite)
        {
            SpritePackingRotation rotation = sprite.packingRotation;
            if (rotation == SpritePackingRotation.None) return tex;
            Texture2D outTex = new Texture2D(tex.width, tex.height);
            if (rotation == SpritePackingRotation.FlipHorizontal)
            {
                for (int x = 0; x < tex.width; x++)
                {
                    for (int y = 0; y < tex.height; y++)
                    {
                        outTex.SetPixel(x, y, tex.GetPixel(tex.width - (x + 1), y));
                    }
                }
            }
            else if (rotation == SpritePackingRotation.FlipVertical)
            {
                for (int x = 0; x < tex.width; x++)
                {
                    for (int y = 0; y < tex.height; y++)
                    {
                        outTex.SetPixel(x, y, tex.GetPixel(x, tex.height - (y - 1)));
                    }
                }
            }
            else if (rotation == SpritePackingRotation.Rotate180)
            {
                for (int x = 0; x < tex.width; x++)
                {
                    for (int y = 0; y < tex.height; y++)
                    {
                        outTex.SetPixel(x, y, tex.GetPixel(tex.width - (x + 1), tex.height - (y - 1)));
                    }
                }
            }
            Texture2D.DestroyImmediate(tex);
            return outTex;
        }

        private static float CalcTriangleArea(Vector2Int a, Vector2Int b, Vector2Int c)
        {
            return Mathf.Abs(((a.x * (b.y - c.y)) + (b.x * (c.y - a.y)) + (c.x * (a.y - b.y))) / 2f);
        }

        private static Texture2D MakeTextureReadable(Texture2D orig)
        {
            Texture2D ret = new Texture2D(orig.width, orig.height);
            RenderTexture tempRt = RenderTexture.GetTemporary(orig.width, orig.height, 0);
            Graphics.Blit(orig, tempRt);
            RenderTexture tmpActiveRt = RenderTexture.active;
            RenderTexture.active = tempRt;
            ret.ReadPixels(new Rect(0f, 0f, tempRt.width, tempRt.height), 0, 0);
            ret.Apply();
            RenderTexture.active = tmpActiveRt;
            RenderTexture.ReleaseTemporary(tempRt);
            return ret;
        }

    }
}
