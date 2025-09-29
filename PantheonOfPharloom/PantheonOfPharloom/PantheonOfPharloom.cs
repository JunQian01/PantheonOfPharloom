using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using InControl;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityExplorer;
//using UnityExplorer;

namespace System.Runtime.CompilerServices
{
    internal static class IsExternalInit { }
}

namespace PantheonOfPharloom
{
    [BepInPlugin("momochi003.pop", "Pantheon of Pharloom", "0.0.0")]
    public sealed class PantheonOfPharloom : BaseUnityPlugin
    {
        public bool CusorEnabled { get; set; } = false;

        public event Action GameLoaded;

        public static PantheonOfPharloom Instance { get; private set; }
        private void Awake()
        {
            Harmony harmony = new("patcher");
            harmony.PatchAll();
            PantheonOfPharloom.Instance = this;
            GameLoaded += () =>
            {
                if (!_initialized)
                {
                    StartCoroutine(InitializeMenu());
                    _initialized = true;
                }
            };
        }

        private static bool _initialized = false;


        
        IEnumerator InitializeMenu()
        {
            /*            _picker = new GameObject("BossPicker");
                        UnityEngine.Object.DontDestroyOnLoad( _picker );
                        var records = EnemyJournalManager.GetAllEnemies();

                        Logger.Log(LogLevel.Info, $"Total enemies found: {records.Count}");
                        foreach ( var record in records )
                        {
                            Logger.Log(LogLevel.Info, $"Boss Name: {record.name}");
                        }

            */

            //ExplorerCore.Log("waiting 5 secods...");
            //yield return new WaitForSeconds(5);

            //ExplorerCore.Log("waited 5 secods...");


            var inv = GameObject.Find("_GameCameras/HudCamera/In-game/Inventory");
            var journal = GameObject.Find("_GameCameras/HudCamera/In-game/Inventory/Journal");
            var border = GameObject.Find("_GameCameras/HudCamera/In-game/Inventory/Border");

            var journal_clone = GameObject.Instantiate(journal, inv.transform);
            var border_clone = GameObject.Instantiate(border, inv.transform);
            yield return new WaitForSeconds(1);
            journal_clone.SetActive(false);
            journal_clone.name = "Bosses";
            /*            foreach (Transform journal_child in journal_clone.transform.Find("Enemy Parent List/Enemy List"))
                        {
                            var go = journal_child.gameObject;
                            var journal_item = go.GetComponent<JournalEntryItem>();

                            ExplorerCore.Log(journal_item.DisplayName);
                        }
            */
            var controller = inv.AddComponent<InventoryUIController>();
            controller.BossesInventory = journal_clone;
            controller.Border = border_clone;
            var control = inv.AddComponent<Activator>();
            controller.ScreenPlane = border_clone.transform.Find("Inventory ScreenPlane").gameObject;
            controller.RegisterEntry(InventoryType.Bosses, controller.BossesInventory, true);
            ExplorerCore.Log($"done new {inv}, {journal}, {journal_clone}, {border_clone}, {controller.ScreenPlane}");

            control.OnActivate = (_) =>
            {
/*                journal_clone.SetActive(true);
                journal_clone.LocateMyFSM("UI Journal").SendEvent("ACTIVATE");
                journal_clone.LocateMyFSM("Inventory Proxy").SendEvent("ACTIVATE");
*/                inv.GetComponent<InventoryUIController>().EnableUI();
            };

            control.OnDeactivate = (_) =>
            {
/*             journal_clone.LocateMyFSM("UI Journal").SendEvent("PANE RESET");
            journal_clone.LocateMyFSM("Inventory Proxy").SendEvent("PANE RESET");
            journal_clone.SetActive(false);
*/
                inv.GetComponent<InventoryUIController>().DisableUI();
            };

        }

        [HarmonyPatch(typeof(JournalItemManager), "GetItems")]
        internal static class Patch_GetItems
        {
            [HarmonyPrefix]
            private static bool Prefix(JournalItemManager __instance, ref List<EnemyJournalRecord> __result)
            {
                if (__instance.gameObject.name == "Bosses")
                {
                    __result = EnemyJournalManager.GetRequiredEnemies().Where(x => BossRegistry.ValidRecords.Contains(x.name)).ToList();
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GameManager), "ReadyForRespawn", new Type[] { typeof(bool) })]
        internal static class Patch_ReadyForRespawn
        {
            [HarmonyPostfix]
            private static void Postfix(bool isFirstLevelForPlayer)
            {
                PantheonOfPharloom.Instance.GameLoaded();
            }
        }

    }
}