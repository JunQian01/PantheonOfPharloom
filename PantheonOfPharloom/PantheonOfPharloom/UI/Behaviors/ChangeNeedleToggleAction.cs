using System;
using System.Collections;
using HarmonyLib;
using MonoMod.RuntimeDetour;
using TMProOld;
using UnityExplorer;

namespace PantheonOfPharloom
{
    class ChangeNeedleToggleAction : ToggleAction
    {
        private const int TOTAL_NAILS = 5;

        private InventoryItemNail inventoryItemNail;

        private InventoryItemCollectableManager manager;

        public override IEnumerator Toggle()
        {
            var old_nail = PlayerData.instance.nailUpgrades;
            var new_nail = (old_nail + 1) % TOTAL_NAILS;

            PlayerData.instance.nailUpgrades = new_nail;

            var displayStates = inventoryItemNail.displayStates;
            var old_obj = displayStates[old_nail].DisplayObject;
            var new_obj = displayStates[new_nail].DisplayObject;

            yield return AnimationUtil.TweenHorizontal(old_obj, new_obj, true, 0.2f, 1f);
            inventoryItemNail.UpdateState();
        }

        static int OverrideNailDamange(PlayerData self)
        {
            return 99999;
        }
        private static Hook _infiniteNailHook = new Hook(
            AccessTools.DeclaredPropertyGetter(typeof(PlayerData), nameof(PlayerData.nailDamage)),
            OverrideNailDamange
        );

        public override IEnumerator Extra()
        {
            yield return null;
        }

        void Awake()
        {
            _infiniteNailHook.Apply();
            if (inventoryItemNail == null)
            {
                ExplorerCore.Log("trying to find nail");
                inventoryItemNail = gameObject.GetComponent<InventoryItemNail>();
                ExplorerCore.Log($"{inventoryItemNail} to find nail");
            }
            if (manager == null)
            {
                manager = gameObject.GetComponentInParent<InventoryItemCollectableManager>();
            }
        }
    }
}