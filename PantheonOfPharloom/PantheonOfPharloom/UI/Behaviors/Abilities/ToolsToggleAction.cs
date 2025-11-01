using System.Collections;
using UnityEngine;

namespace PantheonOfPharloom
{
    class ToolsToggleAction : ToggleAction
    {
        private GameObject _boundOverlay;

        public override IEnumerator Extra()
        {
            if (_boundOverlay.activeSelf)
            {
                Bindings.ToolBindings.RestoreBindings();
                AudioUtil.UIBarbedBraceletUnequip.PlayUI(transform);
            }
            else
            {
                Bindings.ToolBindings.ApplyBindings();
                AudioUtil.UIBarbedBraceletEquip.PlayUI(transform);
            }
            yield return AnimationUtil.Shake(gameObject, 0.1f, new Vector3(0.3f, 0, 0));
            _boundOverlay.SetActive(!_boundOverlay.activeSelf);
        }

        public override IEnumerator Toggle()
        {
            yield return null;
        }

        void Start()
        {
            _boundOverlay = transform.Find("bound_overlay").gameObject;
        }
    }
}