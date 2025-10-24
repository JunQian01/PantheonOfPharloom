using System.Collections;
using UnityEngine;


namespace PantheonOfPharloom
{
    class AbilityToggleAction : ToggleAction
    {
        public string abilityBoolName;

        public SpriteRenderer sprite;
        public override IEnumerator Toggle()
        {
            var enabled = !PlayerData.instance.GetBool(abilityBoolName);
            PlayerData.instance.SetBool(abilityBoolName, enabled);
            PopLogger.Log($"toggled {abilityBoolName} from {enabled} to {!enabled}");

            float duration = 0.1f;
            Vector3 originalPos = transform.localPosition;
            iTween.ShakePosition(gameObject, iTween.Hash(
                "amount", new Vector3(0.1f, 0, 0),
                "time", duration,
                "ignoretimescale", true
            ));
            yield return new WaitForSecondsRealtime(duration);
            SetSpriteColor(enabled);
            PopLogger.Log("returning hjere");
        }

        void SetSpriteColor(bool enabled)
        {
            sprite.color = enabled ? new Color(1.0f, 1.0f, 1.0f) : new Color(0.5f, 0.5f, 0.5f, 1.0f);
        }

        void Start()
        {
            if (PlayerData.instance is not null)
            {
                SetSpriteColor(PlayerData.instance.GetBool(abilityBoolName));
            }
        }
        private void ResetShakePosition(Vector3 originalPos)
        {
            transform.localPosition = originalPos;
        }
    }
}