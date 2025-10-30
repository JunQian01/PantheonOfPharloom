using System.Collections;
using GlobalSettings;
using UnityEngine;

namespace PantheonOfPharloom
{
    class SilkToggleAction : ToggleAction
    {
        private GameObject _boundOverlay;

        public override IEnumerator Toggle()
        {
            yield return null;
        }

        public override IEnumerator Extra()
        {
            if (_boundOverlay.activeSelf)
                AudioUtil.UIBarbedBraceletUnequip.PlayUI(transform);
            else
                AudioUtil.UIBarbedBraceletEquip.PlayUI(transform);
            GameManager.instance.cameraCtrl.ScreenFlash(Colors.Bronze);
            yield return AnimationUtil.Shake(gameObject, 0.1f, new Vector3(0.3f, 0, 0));
            _boundOverlay.SetActive(!_boundOverlay.activeSelf);
        }

        void Start()
        {
            _boundOverlay = transform.Find("bound_overlay")?.gameObject;
        }
    }
}