using System.Collections;
using UnityEngine;


namespace PantheonOfPharloom
{
    class AbilityToggleAction : ToggleAction
    {
        public string abilityBoolName;

        private SpriteRenderer _sprite;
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
            _sprite.color = enabled ? new Color(1.0f, 1.0f, 1.0f) : new Color(0.5f, 0.5f, 0.5f, 1.0f);
            PopLogger.Log("returning hjere");
        }

        private void ResetShakePosition(Vector3 originalPos)
        {
            transform.localPosition = originalPos;
        }
        void Awake()
        {
            if (_sprite is null)
            {
                _sprite = gameObject.GetComponent<SpriteRenderer>();
            }
        }

    }
}