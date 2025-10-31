using UnityEngine;

namespace PantheonOfPharloom
{
    public class ScrollTexture : MonoBehaviour
    {
        // Scroll main texture based on time
        public float scrollSpeed = 0.2f;

        public int direction = -1;
        SpriteRenderer rend;

        private float offsetX;
        void Start()
        {
            rend = GetComponent<SpriteRenderer>();
            offsetX = rend.material.mainTextureOffset.x;
        }

        void Update()
        {
            float offset = Time.unscaledTime * scrollSpeed;
            rend.material.mainTextureOffset = new Vector2(offsetX, offset * direction);
        }
    }
}