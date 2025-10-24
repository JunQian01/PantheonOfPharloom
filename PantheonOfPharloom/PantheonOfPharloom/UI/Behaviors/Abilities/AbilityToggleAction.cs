using System.Collections;
using System.Linq;
using UnityEngine;


namespace PantheonOfPharloom
{
    class AbilityToggleAction : ToggleAction
    {
        public string abilityBoolName;

        public SpriteRenderer sprite;

        private AudioEvent _enableSound;
        private AudioEvent _disableSound;

        private AudioSource _source;

        public override IEnumerator Toggle()
        {
            var enabled = !PlayerData.instance.GetBool(abilityBoolName);
            PlayerData.instance.SetBool(abilityBoolName, enabled);
            PopLogger.Log($"toggled {abilityBoolName} from {enabled} to {!enabled}");

            void PlaySound(AudioEvent sound)
            {
                if (_source is not null)
                {
                    sound.SpawnAndPlayOneShot(_source, transform.position, 0.0f);
                }
            }
            if (enabled)
                PlaySound(_enableSound);
            else
                PlaySound(_disableSound);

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
            _source = Resources.FindObjectsOfTypeAll<AudioSource>().FirstOrDefault(x => x.name == "Audio Player UI");
            var equip = Resources.FindObjectsOfTypeAll<AudioClip>().FirstOrDefault(x => x.name == "ui_tool_equip");
            if (equip is not null)
            {
                _enableSound = new AudioEvent
                {
                    Clip = equip,
                    Volume = 1.0f,
                    PitchMin = 1f,
                    PitchMax = 1.1f
                };
                _disableSound = new AudioEvent
                {
                    Clip = equip,
                    Volume = 1.0f,
                    PitchMin = 0.9f,
                    PitchMax = 0.8f
                };
            }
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