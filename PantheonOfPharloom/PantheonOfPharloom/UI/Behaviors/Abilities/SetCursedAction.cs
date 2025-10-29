using System.Collections;
using GlobalSettings;
using UnityEngine;

namespace PantheonOfPharloom
{
    class SetCursedAction : ToggleAction
    {
        private SpriteRenderer _sprite;

        // private GameObject _toggleEffect;

        private bool IsCursed => PlayerData.instance.CurrentCrestID == Gameplay.CursedCrest.name;
        public override IEnumerator Toggle()
        {
            if (IsCursed)
            {
                CrestUtil.Restore();
                AudioUtil.UIUncursed.PlayUI(transform);
            }
            else
            {
                CrestUtil.Cursed();
                AudioUtil.UICursed.PlayUI(transform);
            }
            // _toggleEffect.SetActive(true);
            PopLogger.Log($"before set color");
            float duration = 0.1f;
            AnimationUtil.Shake(gameObject, duration, new Vector3(0.3f, 0, 0));
            yield return new WaitForSecondsRealtime(duration);
            _sprite.material.color = !IsCursed ? Colors.Disable : Color.white;
            PopLogger.Log($"set color to {_sprite.material.color}");
        }

        void Start()
        {
            _sprite = transform.Find("Group/Parent/Icon/mandrake_icon(Clone)").GetComponent<SpriteRenderer>();
            _sprite.material.color = !IsCursed ? Colors.Disable : Color.white;
        }
    }
}