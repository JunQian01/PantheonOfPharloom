using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using InControl;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityExplorer;
//using UnityExplorer;

namespace PantheonOfPharloom
{
    [BepInPlugin("momochi003.pop", "Pantheon of Pharloom", "0.0.0")]
    public sealed class PantheonOfPharloom : BaseUnityPlugin
    {
        public bool CusorEnabled { get; set; } = false;

        public event Action GameLoaded;

        private GameObject _picker;
        public static PantheonOfPharloom Instance { get; private set; }
        private void Awake()
        {
            Harmony harmony = new Harmony("patcher");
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

        // inventory objects
        private GameObject _screen_plane;


        private HashSet<string> _valid_journal_records = new ()
        {
            ""
        };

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
            _screen_plane = GameObject.Find("_GameCameras/HudCamera/In-game/Inventory/Border/Inventory ScreenPlane");
            var journal_clone = GameObject.Instantiate(journal, inv.transform);

/*            foreach (Transform journal_child in journal_clone.transform.Find("Enemy List Parent/Enemy List"))
            {
                var go = journal_child.gameObject;
                var journal_item = go.GetComponent<JournalEntryItem>();

                ExplorerCore.Log(journal_item.DisplayName);
            }
*/            
            yield return new WaitForSeconds(1);
            var control = inv.AddComponent<Activator>();
            control.Target = journal_clone;
            ExplorerCore.Log($"{inv}, {journal}, {journal_clone}");
            journal_clone.SetActive(false);
            journal_clone.name = "Bosses";

            control.OnActivate = (target) =>
            {
                _screen_plane.GetComponent<DisplayFrozenCamera>().Freeze();
                GameManager.instance.SetIsInventoryOpen(true);
                PlayerData.instance.disablePause = true;
                target.SetActive(true);
                journal_clone.LocateMyFSM("UI Journal").SendEvent("ACTIVATE");
                journal_clone.LocateMyFSM("Inventory Proxy").SendEvent("ACTIVATE");
            };

            control.OnDeactivate = (target) =>
            {
                journal_clone.LocateMyFSM("UI Journal").SendEvent("PANE RESET");
                journal_clone.LocateMyFSM("Inventory Proxy").SendEvent("PANE RESET");
                target.SetActive(false);
                GameManager.instance.SetIsInventoryOpen(false);
                PlayerData.instance.disablePause = false;
                _screen_plane.GetComponent<DisplayFrozenCamera>().Unfreeze();
            };

        }

        void Update()
        {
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


/*        [HarmonyPatch(typeof(GameObject), "SetActive")]
        internal static class Patch_SetActive
        {
            [HarmonyPrefix]
            private static void SetActive(ref bool value)
            {
                
            }
        }
*/    }
}
