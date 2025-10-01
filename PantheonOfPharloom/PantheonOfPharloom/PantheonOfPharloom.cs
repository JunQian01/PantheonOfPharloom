using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using InControl;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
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
                    StartCoroutine(InitializeMenu());
                    _initialized = true;
                }
            };
        }

        private static bool _initialized = false;



        GameObject CreateVerticalButtonGroup(string name)
        {
            var group = new GameObject(name);
            var layout = group.AddComponent<VerticalChildArranger>();
            layout.spacing = 2.5f;
            return group;
        }

        IEnumerator InitializeMenu()
        {
            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();

            var inv = GameObject.Find("_GameCameras/HudCamera/In-game/Inventory");
            var journal = GameObject.Find("_GameCameras/HudCamera/In-game/Inventory/Journal");
            var border = GameObject.Find("_GameCameras/HudCamera/In-game/Inventory/Border");
            var quest_item_template = GameObject.Find("_GameCameras/HudCamera/In-game/Inventory/Quests/Quest List/Main Quests Layout/Template Main Quest Item");

            var border_clone = GameObject.Instantiate(border, inv.transform);

            var journal_clone = GameObject.Instantiate(journal, inv.transform);
            var notes_desc = journal_clone.transform.Find("Notes Desc");

            var challege_buttons = GameObject.Instantiate(CreateVerticalButtonGroup("Challenge Buttons"), notes_desc.transform.position, Quaternion.identity, journal_clone.transform);
            var button1 = GameObject.Instantiate(quest_item_template, challege_buttons.transform);
            button1.name = "Challenge Button 1";
            var quest = button1.GetComponent<InventoryItemMainQuest>();
            quest.Quest.QuestType.displayName = new LocalisedString("Hacky", "Challenge");

            var button2 = GameObject.Instantiate(quest_item_template, challege_buttons.transform);
            button2.name = "Challenge Button 2";
            var quest2 = button2.GetComponent<InventoryItemMainQuest>();
            quest2.Quest.QuestType.displayName = new LocalisedString("Hacky", "Challenge");
            //button2.transform.Find("Main Quest/Group/Text Type").gameObject.GetComponent<TextMeshPro>().SetText("CHALLENGE");

            challege_buttons.GetComponent<VerticalChildArranger>().ArrangeChildren();
            ExplorerCore.Log("GOT EHRE>....");

            var comp = journal_clone.AddComponent<BossesUIController>();
            comp.ChallengeButton1 = button1;
            comp.ChallengeButton2 = button2;

            GameObject.Destroy(notes_desc.gameObject);
            journal_clone.transform.Find("Text Completion").gameObject.SetActive(false);
            GameObject.Destroy(border_clone.transform.Find("PaneListDisplay").gameObject);

            journal_clone.SetActive(false);
            journal_clone.name = "Bosses";


            var controller = inv.AddComponent<InventoryUIController>();
            controller.BossesInventory = journal_clone;
            controller.Border = border_clone;
            var control = inv.AddComponent<Activator>();
            controller.ScreenPlane = border_clone.transform.Find("Inventory ScreenPlane").gameObject;
            controller.RegisterEntry(InventoryType.Bosses, controller.BossesInventory, true);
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

        [HarmonyPatch(typeof(InventoryCursor), "SetTarget", new[] { typeof(Transform) })]
        internal static class Patch_InventoryCursor_SetTarget
        {
            [HarmonyPrefix]
            private static bool Prefix(InventoryCursor __instance, Transform target)
            {
                ExplorerCore.Log(new StackTrace().ToString());
                return true;
            }
        }

    }
}