using System.Collections;
using UnityEngine;

namespace PantheonOfPharloom
{
    class SkillToggleAction : ToggleAction
    {
        private GameObject _boundOverlay;

        public override IEnumerator Toggle()
        {
            if (_boundOverlay.activeSelf)
            {
                Bindings.SkillBindings.RestoreBindings();
                AudioUtil.UIBarbedBraceletUnequip.PlayUI(transform);
            }
            else
            {
                Bindings.SkillBindings.ApplyBindings();
                AudioUtil.UIBarbedBraceletEquip.PlayUI(transform);
            }
            yield return AnimationUtil.Shake(gameObject, 0.1f, new Vector3(0.3f, 0, 0));
            _boundOverlay.SetActive(!_boundOverlay.activeSelf);
        }


        void Start()
        {
            _boundOverlay = transform.Find("bound_overlay").gameObject;
        }
    }
}