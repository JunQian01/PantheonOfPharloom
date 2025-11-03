using System;
using System.Collections;
using GlobalSettings;
using HarmonyLib;
using MonoMod.RuntimeDetour;
using TMProOld;
using UnityEngine;


namespace PantheonOfPharloom
{
    class ChangeNeedleToggleAction : ToggleAction
    {
        private const int TOTAL_NAILS = 5;

        private InventoryItemNail inventoryItemNail;

        private InventoryItemCollectableManager manager;

        private GameObject _boundOverlay;

        public override IEnumerator Extra()
        {
            var old_nail = PlayerData.instance.nailUpgrades;
            var new_nail = (old_nail + 1) % TOTAL_NAILS;

            PlayerData.instance.nailUpgrades = new_nail;

            var displayStates = inventoryItemNail.displayStates;
            var old_obj = displayStates[old_nail].DisplayObject;
            var new_obj = displayStates[new_nail].DisplayObject;

            Audio.InventorySelectionMoveSound.PlayUI(transform);
            yield return AnimationUtil.TweenHorizontal(old_obj, new_obj, true, 0.2f, 1f);
            inventoryItemNail.UpdateState();
        }


        public override IEnumerator Toggle()
        {
            if (_boundOverlay.activeSelf)
            {
                Bindings.NailBindings.RestoreBindings();
                AudioUtil.UIBarbedBraceletUnequip.PlayUI(transform);
            }
            else
            {
                Bindings.NailBindings.ApplyBindings();
                AudioUtil.UIBarbedBraceletEquip.PlayUI(transform);
            }
            yield return AnimationUtil.Shake(gameObject, 0.1f, new Vector3(0.3f, 0, 0));
            _boundOverlay.SetActive(!_boundOverlay.activeSelf);
        }

        void InfiniteNailDamage()
        {
            static int OverrideNailDamange(PlayerData self)
            {
                return 99999;
            }
            new Hook(
                AccessTools.DeclaredPropertyGetter(typeof(PlayerData), nameof(PlayerData.nailDamage)),
                OverrideNailDamange
            ).Apply();
        }

        void Start()
        {
#if DEBUG
            // InfiniteNailDamage();
            // PlayerData.instance.health = 999999;
            // PlayerData.instance.maxHealth = 999999;
#endif
            _boundOverlay = transform.Find("bound_overlay")?.gameObject;
            PopLogger.Log("trying to find nail");
            inventoryItemNail = gameObject.GetComponent<InventoryItemNail>();
            PopLogger.Log($"{inventoryItemNail} to find nail");
            manager = gameObject.GetComponentInParent<InventoryItemCollectableManager>();
        }
    }
}