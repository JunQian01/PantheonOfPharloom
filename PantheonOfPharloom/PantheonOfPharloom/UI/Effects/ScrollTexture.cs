using UnityEngine;

namespace PantheonOfPharloom
{
    public class ScrollTexture : MonoBehaviour
    {
        // Scroll main texture based on time
        float scrollSpeed = 0.5f;
        Renderer rend;

        void Start()
        {
            rend = GetComponent<Renderer> ();
        }

        void Update()
        {
            float offset = Time.unscaledTime * scrollSpeed;
            rend.material.SetTextureOffset("_TextureName", new Vector2(offset, 0));
        }
    }
}