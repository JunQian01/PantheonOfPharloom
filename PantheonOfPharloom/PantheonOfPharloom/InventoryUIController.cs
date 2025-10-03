using System.Collections.Generic;
using UnityEngine;
using TeamCherry.NestedFadeGroup;
using UnityExplorer;
using TMProOld;
using System;
using System.Diagnostics;
using System.Collections;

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

            private string ControlFSMName => Type == InventoryType.Bosses ? "UI Journal" : "UI Inventory";
            private string ProxyFSMName = "Inventory Proxy";
            public InventoryEntry(InventoryType type, GameObject root)
            {
                Type = type;
                Root = root;
            }

            public void SetupFSMEnable(InventoryItemManager.SelectedActionType select = InventoryItemManager.SelectedActionType.Previous)
            {
                Root.LocateMyFSM(ControlFSMName).SendEvent("ACTIVATE");
                var proxy = Root.LocateMyFSM(ProxyFSMName);
                proxy.SendEvent("ACTIVATE");

                if (select != InventoryItemManager.SelectedActionType.LeftMost && select != InventoryItemManager.SelectedActionType.RightMost)
                    return;
                proxy.FsmVariables.FindFsmEnum("Start Selection").Value = select;
            }

            public void SetupFSMDisable()
            {
                Root.LocateMyFSM(ControlFSMName).SendEvent("PANE RESET");
                Root.LocateMyFSM(ProxyFSMName).SendEvent("PANE RESET");
            }
            public void Enable(InventoryItemManager.SelectedActionType select = InventoryItemManager.SelectedActionType.Default)
            {
                Root.SetActive(true);
                SetupFSMEnable(select);
            }

            public void Disable()
            {
                SetupFSMDisable();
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

        IEnumerator TweenPanes(GameObject old, GameObject current, bool toRight, float time)
        {
            Vector3 center_pos = Vector3.zero;
            yield return null;
            float offsetPos = toRight ? -31f : 31f;
            
            iTween.MoveTo(old, iTween.Hash("position", new Vector3(offsetPos, 0f, 0f), "time", time, "islocal", true, "easetype", iTween.EaseType.easeOutSine, "ignoretimescale", true));

            current.transform.localPosition = new Vector3(-offsetPos, 0f, 0f);
            iTween.MoveTo(current, iTween.Hash("position", center_pos, "time", time, "islocal", true, "easetype", iTween.EaseType.easeOutSine, "ignoretimescale", true));

            yield return new WaitForSecondsRealtime(time);
            old.transform.localPosition = center_pos;
            ExplorerCore.Log("tween done");
        }
        public IEnumerator SwitchInventory(InventoryType newType, bool toRight)
        {
            if (_entries.TryGetValue(newType, out var entry))
            {
                var oldInventory = ActiveInventory;
                ActiveInventory = entry;
                gameObject.GetComponent<Activator>().Target = entry.Root;


                ActiveInventory.Root.SetActive(true);
                oldInventory.SetupFSMDisable();

                yield return TweenPanes(oldInventory.Root, ActiveInventory.Root, toRight, 0.45f);

                oldInventory.Disable();
                ActiveInventory.Enable(toRight ? InventoryItemManager.SelectedActionType.LeftMost : InventoryItemManager.SelectedActionType.RightMost);

                Border.gameObject.transform.Find("Pane Name").GetComponent<TextMeshPro>().text = GetActivePaneName(newType);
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
            StartCoroutine(SwitchInventory(types[nextIndex], true));
        }

        public void Previous()
        {
            if (ActiveInventory == null) return;

            ExplorerCore.Log($"Previous on Current inventory: {ActiveInventory.Type}");
            var types = new List<InventoryType>(_entries.Keys);
            var currentIndex = types.IndexOf(ActiveInventory.Type);
            var nextIndex = (currentIndex - 1 + types.Count) % types.Count;
            if (nextIndex == currentIndex) return; // Only one type available
            StartCoroutine(SwitchInventory(types[nextIndex], false));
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
