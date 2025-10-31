using UnityEngine;

namespace PantheonOfPharloom
{
    public class ScrollTexture : MonoBehaviour
    {
        // Scroll main texture based on time
        float scrollSpeed = 0.2f;
        Renderer rend;

        void Start()
        {
            rend = GetComponent<Renderer>();
        }

        void Update()
        {
            float offset = Time.unscaledTime * scrollSpeed;
            rend.material.SetTextureOffset("_MainTex", new Vector2(0, -offset));
        }
    }
}