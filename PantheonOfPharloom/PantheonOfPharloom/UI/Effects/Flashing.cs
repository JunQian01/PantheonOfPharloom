using System.Collections;
using UnityEngine;

namespace PantheonOfPharloom
{
    public class FlashingSprite : MonoBehaviour
    {
        public SpriteRenderer targetSpriteRenderer;
        public Color flashColor = Colors.Bronze;
        public float flashDuration = 0.1f;
        public int numberOfFlashes = 1;

        private Color originalColor;

        void Start()
        {
            targetSpriteRenderer = GetComponent<SpriteRenderer>();
            originalColor = targetSpriteRenderer.color;
        }

        public void FlashOnEnable()
        {
            StartCoroutine(DoFlash(true));
        }

        public void FlashOnDisable()
        {
            StartCoroutine(DoFlash(false));
        }

        private IEnumerator DoFlash(bool enableAfterFlash)
        {
            targetSpriteRenderer.enabled = true;
            for (int i = 0; i < numberOfFlashes; i++)
            {
                targetSpriteRenderer.color = flashColor;
                yield return new WaitForSeconds(flashDuration / 2);
                targetSpriteRenderer.color = originalColor;
                yield return new WaitForSeconds(flashDuration / 2);
            }

            if (enableAfterFlash)
            {
                targetSpriteRenderer.enabled = true;
                targetSpriteRenderer.color = originalColor;
            }
            else
            {
                targetSpriteRenderer.enabled = false;
            }
        }
    }
}