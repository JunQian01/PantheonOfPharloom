using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PantheonOfPharloom
{
    public static class Texture2DUtil
    {
        public static Texture2D ShiftHue(this Texture2D source, float hueShift, float satBoost = 1f, float valBoost = 1f)
        {
            if (source == null)
            {
                return null;
            }

            Texture2D tex = new(source.width, source.height, source.format, false);
            Color[] pixels = source.GetPixels();

            for (int i = 0; i < pixels.Length; i++)
            {
                Color c = pixels[i];
                Color.RGBToHSV(c, out float h, out float s, out float v);

                h = (h + hueShift) % 1f;
                if (h < 0f) h += 1f;

                s = Mathf.Clamp01(s * satBoost);
                v = Mathf.Clamp01(v * valBoost);

                pixels[i] = Color.HSVToRGB(h, s, v);
                pixels[i].a = c.a; // preserve alpha
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }
        public static Texture2D CopyTexture(this Texture2D orig)
        {
            RenderTexture renderTex = RenderTexture.GetTemporary(
                orig.width,
                orig.height,
                0,
                RenderTextureFormat.Default,
                RenderTextureReadWrite.Linear);

            Graphics.Blit(orig, renderTex);
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = renderTex;
            Texture2D readableText = new Texture2D(orig.width, orig.height);
            readableText.ReadPixels(new Rect(0, 0, renderTex.width, renderTex.height), 0, 0);
            readableText.Apply();
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(renderTex);
            return readableText;
        }
    }

}