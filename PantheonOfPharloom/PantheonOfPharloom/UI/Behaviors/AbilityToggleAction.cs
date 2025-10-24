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
            AnimationUtil.Shake(gameObject, duration, new Vector3(0.1f, 0, 0));
            yield return new WaitForSecondsRealtime(duration);
            SetSpriteColor(enabled);
            PopLogger.Log("returning hjere");
        }

        void SetSpriteColor(bool enabled)
        {
            sprite.material.color = enabled ? Color.white : Colors.Disable;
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