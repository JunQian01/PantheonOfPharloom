using System;
using System.Collections.Generic;
using System.Text;
using TeamCherry.NestedFadeGroup;
using UnityEngine;
using UnityExplorer;

namespace PantheonOfPharloom
{
    internal class InventoryUIController : MonoBehaviour
    {
        public GameObject Border { get; set; }

        public GameObject Journal { get; set; }

        public GameObject ScreenPlane { get; set; }

        public void EnableUI()
        {
            Journal.SetActive(true);
            Journal.LocateMyFSM("UI Journal").SendEvent("ACTIVATE");
            Journal.LocateMyFSM("Inventory Proxy").SendEvent("ACTIVATE");

/*            EventRegister.SendEvent("INVENTORY OPENED");
            Border.GetComponent<NestedFadeGroupBase>().FadeTo(1f, 0.2f, AnimationCurve.Linear(0, 0, 1, 1), true);
            ScreenPlane.GetComponent<DisplayFrozenCamera>().Freeze();
            GameManager.instance.SetIsInventoryOpen(true);
            PlayerData.instance.disablePause = true;
            ExplorerCore.Log("Enabled UI");
*/        }

        public void DisableUI()
        {
            Journal.LocateMyFSM("UI Journal").SendEvent("PANE RESET");
            Journal.LocateMyFSM("Inventory Proxy").SendEvent("PANE RESET");
            Journal.SetActive(false);

/*            GameManager.instance.SetIsInventoryOpen(false);
            PlayerData.instance.disablePause = false;
            EventRegister.SendEvent("INVENTORY CLOSED");
            ScreenPlane.GetComponent<DisplayFrozenCamera>().Unfreeze();
            Border.GetComponent<NestedFadeGroupBase>().FadeTo(0f, 0.2f, AnimationCurve.Linear(0, 0, 1, 1), true);
            ExplorerCore.Log("Disabled UI");
*/        }
    }
}
