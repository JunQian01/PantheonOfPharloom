using System;
using System.Collections;
using HarmonyLib;
using MonoMod.RuntimeDetour;
using TMProOld;
using UnityEngine;


namespace PantheonOfPharloom
{
    class ChangeToolsAction : ToggleAction
    {
        private readonly int MAX_UPGRADES = 5;
        private InventoryItemCollectable _inventoryItemCollectable;

        private InventoryItemExtraDescription _desc;

        private GameObject _desc_go;

        public bool ready = false;

        private GameObject _descPane;
        IEnumerator DoUpdateEffect()
        {
            float duration = 0.1f;
            AnimationUtil.Shake(gameObject, duration, new Vector3(0.3f, 0, 0));
            yield return new WaitForSecondsRealtime(duration);
            _inventoryItemCollectable.UpdateItemDisplay();
            _desc_go?.SetActive(false);
            _desc_go?.SetActive(true);
            _descPane.SetActive(false);
            _descPane.SetActive(true);
        }
        public override IEnumerator Toggle()
        {
            var prev_state = PlayerData.instance.ToolKitUpgrades;
            var new_state = (prev_state + 1) % MAX_UPGRADES;
            PopLogger.Log($"{prev_state} -> {new_state}");
            PlayerData.instance.ToolKitUpgrades = new_state;
            yield return DoUpdateEffect();
        }

        public override IEnumerator Extra()
        {
            var prev_state = PlayerData.instance.ToolPouchUpgrades;
            var new_state = (prev_state + 1) % MAX_UPGRADES;
            PopLogger.Log($"{prev_state} -> {new_state}");
            PlayerData.instance.ToolPouchUpgrades = new_state;
            yield return DoUpdateEffect();
        }

        void Start()
        {
            _inventoryItemCollectable = gameObject.GetComponent<InventoryItemCollectable>();
            _desc = gameObject.GetComponent<InventoryItemExtraDescription>();

            PopLogger.Log(_desc.extraDescPrefab);
            PopLogger.Log(_desc.descSectionParent);

            if (InventoryItemExtraDescription._spawnedExtraDescriptions.TryGetValue(_desc.ExtraDescPrefab, out var desc_go))
            {
                desc_go.transform.position += new Vector3(0f, 3f, 0f);
                _desc_go = desc_go;
            }

            _inventoryItemCollectable.OnSelected += (sel) =>
            {
                _desc_go.SetActive(true);
            };
            _inventoryItemCollectable.OnDeselected += (sel) =>
            {
                _desc_go?.SetActive(false);
            };
            _descPane = gameObject.GetComponentInParent<InventoryItemCollectableManager>().transform.Find("Description Pane")?.gameObject;
            // _inventoryItemCollectable.UpdateDisplay();
            // _inventoryItemCollectable.UpdateItemDisplay();
            // _desc.OnUpdateDisplay(_inventoryItemCollectable);
        }
    }
}