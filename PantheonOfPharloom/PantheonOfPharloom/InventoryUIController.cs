using System.Collections.Generic;
using UnityEngine;
using TeamCherry.NestedFadeGroup;
using UnityExplorer;
using TMProOld;
using System;
using System.Diagnostics;

namespace PantheonOfPharloom
{
    public enum InventoryType
    {
        Bosses,
        BossRush
    }

    public class InventoryUIController : MonoBehaviour
    {
        // Represents one inventory tab/type and its behavior
        public class InventoryEntry
        {
            public InventoryType Type { get; }
            public GameObject Root { get; }

            public InventoryEntry(InventoryType type, GameObject root)
            {
                Type = type;
                Root = root;
            }

            public void Enable()
            {
                Root.SetActive(true);

                switch (Type)
                {
                    case InventoryType.Bosses:
                        Root.LocateMyFSM("UI Journal").SendEvent("ACTIVATE");
                        Root.LocateMyFSM("Inventory Proxy").SendEvent("ACTIVATE");
                        break;
                    case InventoryType.BossRush:
                        Root.LocateMyFSM("UI Inventory").SendEvent("ACTIVATE");
                        Root.LocateMyFSM("Inventory Proxy").SendEvent("ACTIVATE");
                        break;
                }
            }

            public void Disable()
            {
                switch (Type)
                {
                    case InventoryType.Bosses:
                        Root.LocateMyFSM("UI Journal").SendEvent("PANE RESET");
                        Root.LocateMyFSM("Inventory Proxy").SendEvent("PANE RESET");
                        break;
                    case InventoryType.BossRush:
                        Root.LocateMyFSM("UI Inventory").SendEvent("PANE RESET");
                        Root.LocateMyFSM("Inventory Proxy").SendEvent("PANE RESET");
                        break;
                }

                Root.SetActive(false);
            }
        }

        // Core UI references
        public GameObject Border { get; set; }
        public GameObject ScreenPlane { get; set; }

        private readonly Dictionary<InventoryType, InventoryEntry> _entries = new();
        public InventoryEntry ActiveInventory { get; private set; }

        public void RegisterEntry(InventoryType type, GameObject root, bool setActive = false)
        {
            _entries[type] = new InventoryEntry(type, root);
            if (setActive)
            {
                ActiveInventory = _entries[type];
                gameObject.GetComponent<Activator>().Target = ActiveInventory.Root;
            }
        }

        public void SwitchInventory(InventoryType newType)
        {
            ActiveInventory?.Disable();
            if (_entries.TryGetValue(newType, out var entry))
            {
                Border.gameObject.transform.Find("Pane Name").GetComponent<TextMeshPro>().text = GetActivePaneName(newType);
                ActiveInventory = entry;
                gameObject.GetComponent<Activator>().Target = entry.Root;
                ActiveInventory.Enable();
                ExplorerCore.Log($"Switched inventory to {newType}");
            }
            else
            {
                ExplorerCore.LogError($"No inventory entry registered for {newType}");
            }
        }

        public void Next()
        {
            if (ActiveInventory == null) return;

            ExplorerCore.Log($"Next on Current inventory: {ActiveInventory.Type}");
            var types = new List<InventoryType>(_entries.Keys);
            var currentIndex = types.IndexOf(ActiveInventory.Type);
            var nextIndex = (currentIndex + 1) % types.Count;
            if (nextIndex == currentIndex) return; // Only one type available
            SwitchInventory(types[nextIndex]);
        }

        public void Previous()
        {
            if (ActiveInventory == null) return;

            ExplorerCore.Log($"Previous on Current inventory: {ActiveInventory.Type}");
            var types = new List<InventoryType>(_entries.Keys);
            var currentIndex = types.IndexOf(ActiveInventory.Type);
            var nextIndex = (currentIndex - 1 + types.Count) % types.Count;
            if (nextIndex == currentIndex) return; // Only one type available
            SwitchInventory(types[nextIndex]);
        }

        private string GetActivePaneName(InventoryType newType)
        {
            return
                newType switch
                {
                    InventoryType.Bosses => "Bosses",
                    InventoryType.BossRush => "Boss Rush",
                    _ => "Unknown"
                };
        }

        void UpdatePaneInfo()
        {
            Border.gameObject.transform.Find("Pane Name").GetComponent<TextMeshPro>().text = GetActivePaneName(ActiveInventory.Type);
        }

        public void EnableUI()
        {
            ExplorerCore.Log("Enabled UI");

            EventRegister.SendEvent("INVENTORY OPENED");
            Border.GetComponent<NestedFadeGroupBase>()
                  .FadeTo(1f, 0.2f, AnimationCurve.Linear(0, 0, 1, 1), true);
            ScreenPlane.GetComponent<DisplayFrozenCamera>().Freeze();
            GameManager.instance.SetIsInventoryOpen(true);
            PlayerData.instance.disablePause = true;

            UpdatePaneInfo();
            ActiveInventory?.Enable();
            ExplorerCore.Log("Enabled UI done");
        }

        public void DisableUI()
        {
            ActiveInventory?.Disable();

            GameManager.instance.SetIsInventoryOpen(false);
            PlayerData.instance.disablePause = false;
            EventRegister.SendEvent("INVENTORY CLOSED");
            ScreenPlane.GetComponent<DisplayFrozenCamera>().Unfreeze();
            Border.GetComponent<NestedFadeGroupBase>()
                  .FadeTo(0f, 0.2f, AnimationCurve.Linear(0, 0, 1, 1), true);
            ExplorerCore.Log("Disabled UI");
        }

    }
}
