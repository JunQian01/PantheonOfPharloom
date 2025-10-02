using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using HutongGames.PlayMaker;
using InControl;
using MonoMod.RuntimeDetour;
using PantheonOfPharloom.Actions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using TeamCherry.Localization;
using TMProOld;
using UnityEngine;
using UnityEngine.UI;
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
                    var hook = new Hook(
                        typeof(Language).GetMethod("Get", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(string), typeof(string) }, null),
                        (Func<Func<string, string, string>, string, string, string>)((orig, key, sheetTitle) =>
                        {
                            if (key == "Hacky")
                            {
                                return sheetTitle;
                            }
                            return orig(key, sheetTitle);
                        })
                    );
                    hook.Apply();

                    var hook2 = new Hook(typeof(Language).GetMethod("Has", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(string), typeof(string) }, null),
                        (Func<Func<string, string, bool>, string, string, bool>)((orig, key, sheetTitle) =>
                        {
                            if (key == "Hacky")
                            {
                                return true;
                            }
                            return orig(key, sheetTitle);
                        })
                    );
                    hook2.Apply();
                    StartCoroutine(InitializeMenu());
                    _initialized = true;
                }
            };
        }

        private static bool _initialized = false;



        GameObject CreateVerticalButtonGroup(string name)
        {
            var group = new GameObject(name);
            var layout = group.AddComponent<ChildArranger>();
            layout.spacing = 2.5f;
            return group;
        }

        public static void PatchInventoryProxy(InventoryUIController controller, PlayMakerFSM fsm)
        {
            var lstate = fsm.GetState("Move Pane L");
            ExplorerCore.Log(lstate.Actions.Length);
            lstate.InsertAction(0, new InventoryToggleAction(controller, InventoryToggleAction.MoveDirection.Left));
            ExplorerCore.Log(lstate.Actions.Length);


            var rstate = fsm.GetState("Move Pane R");
            ExplorerCore.Log(rstate.Actions.Length);
            rstate.InsertAction(0, new InventoryToggleAction(controller, InventoryToggleAction.MoveDirection.Right));
            ExplorerCore.Log(rstate.Actions.Length);
            ExplorerCore.Log("Patched Inventory Proxy");
        }

        IEnumerator InitializeMenu()
        {
            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();

            var inv = GameObject.Find("_GameCameras/HudCamera/In-game/Inventory");
            var journal = GameObject.Find("_GameCameras/HudCamera/In-game/Inventory/Journal");
            var item_inv = GameObject.Find("_GameCameras/HudCamera/In-game/Inventory/Inv");
            var border = GameObject.Find("_GameCameras/HudCamera/In-game/Inventory/Border");
            var quest_item_template = GameObject.Find("_GameCameras/HudCamera/In-game/Inventory/Quests/Quest List/Main Quests Layout/Template Main Quest Item");

            var border_clone = GameObject.Instantiate(border, inv.transform);

            var journal_clone = GameObject.Instantiate(journal, inv.transform);
            var item_clone = GameObject.Instantiate(item_inv, inv.transform);
            var notes_desc = journal_clone.transform.Find("Notes Desc");

            var challege_buttons = GameObject.Instantiate(CreateVerticalButtonGroup("Challenge Buttons"), notes_desc.transform.position, Quaternion.identity, journal_clone.transform);
            var button1 = GameObject.Instantiate(quest_item_template, challege_buttons.transform);
            button1.name = "Challenge Button 1";
            var quest = button1.GetComponent<InventoryItemMainQuest>();
            quest.Quest.QuestType.displayName = new LocalisedString("Challenge", "Hacky");

            var button2 = GameObject.Instantiate(quest_item_template, challege_buttons.transform);
            button2.name = "Challenge Button 2";
            var quest2 = button2.GetComponent<InventoryItemMainQuest>();
            quest2.Quest.QuestType.displayName = new LocalisedString("Challenge", "Hacky");
            //button2.transform.Find("Main Quest/Group/Text Type").gameObject.GetComponent<TextMeshPro>().SetText("CHALLENGE");
            var selectable_list = challege_buttons.AddComponent<SelectableButtonList>();
            selectable_list.Buttons = new List<GameObject> { button1, button2 };
            selectable_list.enabled = false;



            challege_buttons.GetComponent<ChildArranger>().ArrangeChildrenVertical();
            ExplorerCore.Log("GOT EHRE>....");



            GameObject.Destroy(notes_desc.gameObject);
            journal_clone.transform.Find("Text Completion").gameObject.SetActive(false);
            GameObject.Destroy(border_clone.transform.Find("PaneListDisplay").gameObject);

            item_clone.AddComponent<BossRushUIController>();
            var comp = journal_clone.AddComponent<BossesUIController>();
            journal_clone.name = "Bosses";


            var controller = inv.AddComponent<InventoryUIController>();



            // TODO: figure out why patching here doesnt work
            // PatchInventoryProxy(controller, journal_clone.LocateMyFSM("Inventory Proxy"));
            // PatchInventoryProxy(controller, item_clone.LocateMyFSM("Inventory Proxy"));

            journal_clone.SetActive(false);
            item_clone.SetActive(false);


            controller.Border = border_clone;
            var control = inv.AddComponent<Activator>();
            controller.ScreenPlane = border_clone.transform.Find("Inventory ScreenPlane").gameObject;
            controller.RegisterEntry(InventoryType.Bosses, journal_clone, true);
            controller.RegisterEntry(InventoryType.BossRush, item_clone, false);
            ExplorerCore.Log($"done new {inv}, {journal}, {journal_clone}, {border_clone}, {controller.ScreenPlane}, {challege_buttons}");

            control.OnActivate = (_) =>
            {
                inv.GetComponent<InventoryUIController>().EnableUI();
            };

            control.OnDeactivate = (_) =>
            {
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

        [HarmonyPatch(typeof(JournalItemManager), "SetDisplay", new[] { typeof(InventoryItemSelectable) })]
        internal static class Patch_SetDisplay
        {
            [HarmonyPrefix]
            private static bool Prefix(JournalItemManager __instance, InventoryItemSelectable selectable)
            {
                if (__instance == null || selectable == null) return true;
                if (__instance.gameObject == null) return true;
                if (__instance.gameObject.name == "Bosses")
                {
                    //ExplorerCore.Log(selectable);
                    __instance.gameObject.GetComponent<BossesUIController>().BossItemSelected?.Invoke(selectable);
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