using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PantheonOfPharloom
{
    public static class Texture2DUtil
    {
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