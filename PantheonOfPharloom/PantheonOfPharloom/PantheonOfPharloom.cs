using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using InControl;
using MonoMod.RuntimeDetour;
using PantheonOfPharloom.Actions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using TeamCherry.Localization;
using TMProOld;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

//

namespace System.Runtime.CompilerServices
{
    internal static class IsExternalInit { }
}

namespace PantheonOfPharloom
{
    [BepInPlugin("momochi003.pop", "Pantheon of Pharloom", "1.4.0")]
    public sealed class PantheonOfPharloom : BaseUnityPlugin
    {

#if DEBUG
        public ConfigEntry<bool> InfiniteNailDamage;
#endif
        public bool CusorEnabled { get; set; } = false;

        public event Action GameLoaded;

        public static PantheonOfPharloom Instance { get; private set; }

        public static Dictionary<string, GameObject> PreloadedObjects { get; } = new Dictionary<string, GameObject>();
        public static bool ForceDisableUI { get; private set; }


        void BindConfigs()
        {
#if DEBUG
            InfiniteNailDamage = Config.Bind("Cheats", "Infinite nail damage", false, "Enable infinite nail damage");
#endif
            ModConfig.Initialize(Config);
            BossConfig.Initialize(Config);
            BindingsConfig.Initialize(Config);
        }
        GameObject CreatePrefab(GameObject original)
        {
            var clone = GameObject.Instantiate(original);
            DontDestroyOnLoad(clone);
            clone.SetActive(false);
            PopLogger.Log($"Created new game object: {clone}");
            return clone;
        }

        private static bool _initializingMenu = false;
        private void Awake()
        {
            BindConfigs();

            Harmony harmony = new("patcher");
            harmony.PatchAll();

            Hooks.Initialize();

            PantheonOfPharloom.Instance = this;

            SceneManager.activeSceneChanged += (from, to) =>
            {
                // menu loaded
                if (to.name == "Menu_Title")
                {
                    if (_initialized) return;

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

                    GameManager.instance.OnBeforeFinishedSceneTransition += () =>
                    {
                        static void Once()
                        {
                            GameManager.instance.OnFinishedSceneTransition -= Once;
                            // hacky fix for now, maybe will revisit
                            CoroutineUtil.WaitAndExecute(0.5f, () => { ForceDisableUI = false; });
                            PopLogger.Log("enabled input;");
                        }
                        ForceDisableUI = true;
                        PopLogger.Log("disabled input;");
                        GameManager.instance.OnFinishedSceneTransition += Once;
                    };
                    _initialized = true;
                }

            };
            GameLoaded += () =>
            {
                if (_initializingMenu) return;
                PopLogger.Log("trying to initialize menu....");
                if (BossRushController.Instance is null)
                {
                    GameManager.instance.gameObject.AddComponent<BossRushController>();
                }
                BossRushController.Instance.Reset(false);
                Bindings.Reset();
                _initializingMenu = true;
                StartCoroutine(InitializeMenu());
            };

            BossLists.Initialize();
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
            PopLogger.Log(lstate.Actions.Length);
            lstate.InsertAction(0, new InventoryToggleAction(controller, InventoryToggleAction.MoveDirection.Left));
            PopLogger.Log(lstate.Actions.Length);


            var rstate = fsm.GetState("Move Pane R");
            PopLogger.Log(rstate.Actions.Length);
            rstate.InsertAction(0, new InventoryToggleAction(controller, InventoryToggleAction.MoveDirection.Right));
            PopLogger.Log(rstate.Actions.Length);
            PopLogger.Log("Patched Inventory Proxy");
        }

        GameObject CreateButtonFromQuest(GameObject quest_template, string name, string topText, string bottomText, Transform parent, Color? color = null, string overrideQuestName = null)
        {
            var button1 = GameObject.Instantiate(quest_template, parent);
            button1.name = name;
            Destroy(button1.GetComponent<InventoryItemMainQuest>());
            Destroy(button1.GetComponent<InventoryItemExtraDescription>());
            Destroy(button1.transform.Find("Sub Quests Layout").gameObject);
            button1.transform.Find("Main Quest/Group/Amount Icons").gameObject.SetActive(false);
            button1.transform.Find("Main Quest/Group/New Item Orb").gameObject.SetActive(false);
            button1.transform.Find("Main Quest/Group/Text Type").gameObject.GetComponent<TMProOld.TextMeshPro>().text = topText;
            if (color.HasValue)
            {
                button1.transform.Find("Main Quest/Group/Text Type").gameObject.GetComponent<TMProOld.TextMeshPro>().color = color.Value;
            }
            if (overrideQuestName != null)
            {
                // A missing quest (e.g. a DLC quest on an older build) must not break the whole menu.
                var quest = QuestManager.GetQuest(overrideQuestName);
                if (quest?.QuestType?.Icon != null)
                {
                    button1.transform.Find("Main Quest/Group/Icon").GetComponent<SpriteRenderer>().sprite = quest.QuestType.Icon;
                }
                else
                {
                    PopLogger.LogWarning($"Quest icon not found for {overrideQuestName}");
                }
            }
            button1.transform.Find("Main Quest/Group/Text Name").gameObject.GetComponent<TMProOld.TextMeshPro>().text = bottomText;
            return button1;
        }

        void CloneMemoryUseMsg(GameObject memory_use, GameObject parent)
        {
            var new_msg = GameObject.Instantiate(memory_use, parent.transform);
            var text_go = new_msg.transform.Find("Text");
            new_msg.name = "Disabled Overlay";
            Destroy(text_go.GetComponent<SetTextMeshProGameText>());
            text_go.GetComponent<TextMeshPro>().text = Loc.T("Cannot use this menu when boss rush is active.", "BOSS 连战进行中，无法使用此菜单。");
        }

        IEnumerator InitializeMenu()
        {
            _initializingMenu = true;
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

            var button1 = CreateButtonFromQuest(quest_item_template, "Challenge Button 1", Loc.T("CHALLENGE", "挑战"), "", challege_buttons.transform);
            var button2 = CreateButtonFromQuest(quest_item_template, "Challenge Button 2", Loc.T("CHALLENGE", "挑战"), "", challege_buttons.transform);
            //button2.transform.Find("Main Quest/Group/Text Type").gameObject.GetComponent<TextMeshPro>().SetText("CHALLENGE");
            var selectable_list = challege_buttons.AddComponent<SelectableButtonList>();
            selectable_list.Buttons = new List<GameObject> { button1, button2 };
            selectable_list.enabled = false;



            challege_buttons.GetComponent<ChildArranger>().ArrangeChildrenVertical();
            PopLogger.Log("GOT EHRE>....");



            GameObject.Destroy(notes_desc.gameObject);
            journal_clone.transform.Find("Text Completion").gameObject.SetActive(false);
            GameObject.Destroy(border_clone.transform.Find("PaneListDisplay").gameObject);


            var act_buttons = Instantiate(CreateVerticalButtonGroup("Act Buttons"), item_clone.transform.position + new Vector3(4f, -2.5f, 0f), Quaternion.identity, item_clone.transform);
            // Five buttons now share roughly the vertical space that four used to take.
            act_buttons.GetComponent<ChildArranger>().spacing = 2.0f;

            var act1_button = CreateButtonFromQuest(quest_item_template, "Act 1", Loc.T("ACT I", "第一幕"), Loc.T("Judge", "审判者"), act_buttons.transform, Colors.Pharloom, "Grand Gate Bellshrines");
            var act2_button = CreateButtonFromQuest(quest_item_template, "Act 2", Loc.T("ACT II", "第二幕"), Loc.T("Sinner", "罪人"), act_buttons.transform, Colors.Citadel, "Citadel Investigate");
            var act3_button = CreateButtonFromQuest(quest_item_template, "Act 3", Loc.T("ACT III", "第三幕"), Loc.T("Void", "虚空"), act_buttons.transform, Colors.Abyss, "Black Thread Pt6 Flower");
            var sorrow_button = CreateButtonFromQuest(quest_item_template, "Sea of Sorrow", Loc.T("SEA OF SORROW", "悲恸之海"), Loc.T("Sorrow", "悲恸"), act_buttons.transform, Colors.Sea, "Bay Crest");
            var act4_button = CreateButtonFromQuest(quest_item_template, "Pharloom", Loc.T("FINAL SYMPHONY", "终章交响曲"), Loc.T("Silk & Song", "丝与歌"), act_buttons.transform, Colors.Final, "Save the Fleas");

            var spool_group_go = item_clone.transform.Find("Inv_Items/Needle Shift/Spool Group").gameObject;
            var spool_group = spool_group_go.GetComponent<InventoryItemParent>();

            var spool_pieces_go = item_clone.transform.Find("Inv_Items/Needle Shift/Spool Pieces").gameObject;
            var spool_pieces = spool_pieces_go.GetComponent<InventoryItemSpoolPieces>();

            // up, down, left, right
            var comp1 = act1_button.AddComponent<PantheonSelectable>();
            comp1.displayName = Loc.T("Symphony of the Judge", "审判者交响曲");
            comp1.description = Loc.T("Face the Judge's harsh trial", "直面审判者的严酷试炼");
            comp1.cursorGlow = Colors.Pharloom;

            var comp2 = act2_button.AddComponent<PantheonSelectable>();
            comp2.displayName = Loc.T("Symphony of the Sinner", "罪人交响曲");
            comp2.description = Loc.T("Walk the path of a Sinner", "踏上罪人之路");
            comp2.cursorGlow = Colors.Citadel;

            var comp3 = act3_button.AddComponent<PantheonSelectable>();
            comp3.displayName = Loc.T("Symphony of the Void", "虚空交响曲");
            comp3.description = Loc.T("Face what the Void has claimed", "直面虚空所吞噬之物");
            comp3.cursorGlow = Colors.Abyss;

            var comp_sorrow = sorrow_button.AddComponent<PantheonSelectable>();
            comp_sorrow.displayName = Loc.T("Symphony of Sorrow", "悲恸之海交响曲");
            comp_sorrow.description = Loc.T("Face the terrors that drift in the Sea of Sorrow", "直面漂流于悲恸之海的可怖之物");
            comp_sorrow.cursorGlow = Colors.Sea;

            var comp4 = act4_button.AddComponent<PantheonSelectable>();
            comp4.displayName = Loc.T("Symphony of Silk & Song", "丝与歌交响曲");
            comp4.description = Loc.T("The final trial. Sounds of every battle wovenn into one", "最终试炼。将所有战斗之声编织为一");
            comp4.cursorGlow = Colors.Final;

            // var rel_pos = act_buttons.AddComponent<PositionRelativeTo>();
            // rel_pos.inSpace = spool_group_go.transform;
            // rel_pos.offset = new Vector3(20f, 0f, 0f);

            // up, down, left, right
            comp1.Selectables = new InventoryItemSelectable[4] { null, comp2, spool_pieces, null };
            comp2.Selectables = new InventoryItemSelectable[4] { comp1, comp3, spool_pieces, null };
            comp3.Selectables = new InventoryItemSelectable[4] { comp2, comp_sorrow, spool_group, null };
            comp_sorrow.Selectables = new InventoryItemSelectable[4] { comp3, comp4, spool_group, null };
            comp4.Selectables = new InventoryItemSelectable[4] { comp_sorrow, null, spool_group, null };

            var empty_list = new InventoryItemSelectableDirectional.SelectableList()
            {
                Selectables = new List<InventoryItemSelectable>()
            };
            comp1.FallbackSelectables = new InventoryItemSelectableDirectional.SelectableList[4] { empty_list, empty_list, empty_list, empty_list };
            comp2.FallbackSelectables = new InventoryItemSelectableDirectional.SelectableList[4] { empty_list, empty_list, empty_list, empty_list };
            comp3.FallbackSelectables = new InventoryItemSelectableDirectional.SelectableList[4] { empty_list, empty_list, empty_list, empty_list };
            comp_sorrow.FallbackSelectables = new InventoryItemSelectableDirectional.SelectableList[4] { empty_list, empty_list, empty_list, empty_list };
            comp4.FallbackSelectables = new InventoryItemSelectableDirectional.SelectableList[4] { empty_list, empty_list, empty_list, empty_list };

            spool_group.Selectables[(int)InventoryItemManager.SelectionDirection.Right] = comp1;
            spool_pieces.Selectables[(int)InventoryItemManager.SelectionDirection.Right] = comp1;

            var manager = item_clone.GetComponent<InventoryItemCollectableManager>();
            manager.rightMostSelectables[0] = comp4;


            var display_message = item_clone.transform.Find("Memory Use Msg").gameObject;
            CloneMemoryUseMsg(display_message, item_clone);
            CloneMemoryUseMsg(display_message, journal_clone);

            AudioUtil.InitializeClips();
            SpriteUtil.InitializeSprites();

            item_clone.AddComponent<BossRushUIController>();
            item_clone.AddComponent<DisableInventory>();
            item_clone.name = "BossRush";

            journal_clone.AddComponent<BossesUIController>();
            journal_clone.AddComponent<DisableInventory>();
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
            controller.RegisterEntry(InventoryType.BossRush, item_clone, true);
            controller.RegisterEntry(InventoryType.Bosses, journal_clone, false);
            PopLogger.Log($"done new {inv}, {journal}, {journal_clone}, {border_clone}, {controller.ScreenPlane}, {challege_buttons}");

            control.OnActivate = (_) =>
            {
                inv.GetComponent<InventoryUIController>().EnableUI();
            };

            control.OnDeactivate = (_) =>
            {
                inv.GetComponent<InventoryUIController>().DisableUI();
            };
            _initializingMenu = false;
        }


        [HarmonyPatch(typeof(JournalItemManager), "GetItems")]
        internal static class Patch_GetItems
        {
            [HarmonyPrefix]
            private static bool Prefix(JournalItemManager __instance, ref List<EnemyJournalRecord> __result)
            {
                if (__instance.gameObject.name == "Bosses")
                {
                    PopLogger.Log("Patching boss journal records...");
                    List<EnemyJournalRecord> list = [];
                    foreach (var record in EnemyJournalManager.GetAllEnemies().Where(x => BossRegistry.ValidRecords.Contains(x.name)))
                    {
                        // some custom handling
                        if (record.name == "Shakra" || record.name == "Blue Assistant")
                        {
                            if (PlayerData.instance.blackThreadWorld)
                            {
                                record.isAlwaysUnlocked = true;
                            }
                        }
                        // DLC records need kills logged in PlayerData; unlock them so the
                        // bosses are selectable even on saves made before the DLC.
                        if (BossRegistry.SeaOfSorrowRecords.Contains(record.name))
                        {
                            record.isAlwaysUnlocked = true;
                        }
                        // if (BossRegistry.HasVoidVersion(record.name))
                        // {
                        //     var copy = Instantiate(record);
                        //     copy.displayName = new LocalisedString($"Lost {record.DisplayName}", "Hacky");
                        //     copy.name = $"Lost {record.name}";
                        //     _cachedRecords[copy.name] = copy;
                        //     copy.isAlwaysUnlocked = record.IsVisible || record.IsAlwaysUnlocked;
                        //     list.Add(copy);
                        // }
                        list.Add(record);
                    }
                    __result = list;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(InventoryItemCollectableManager), "GetItems")]
        internal static class PatchInventory_GetItems
        {
            [HarmonyPrefix]
            private static bool Prefix(InventoryItemCollectableManager __instance, ref List<CollectableItem> __result)
            {

                if (__instance.gameObject.name == "BossRush")
                {
                    __result = new List<CollectableItem>()
                    {
                        // CreateCloneCollectable("Wood Witch Item", "Toggle Curse", "Twisted Bud", "Apply cursed bindings.", false),
                        // CreateCloneCollectable("Dresses", "Toggle Cloak", "", "", true)
                    };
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
                    PopLogger.Log(selectable);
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
                if (isFirstLevelForPlayer)
                {
                    PopLogger.Log("called game loaded....");
                    PantheonOfPharloom.Instance.GameLoaded();
                }
            }
        }


        [HarmonyPatch(typeof(GameManager), "SaveGame", new[]
        {
            typeof(int),
            typeof(Action<bool>),
            typeof(bool),
            typeof(AutoSaveName)
        })]
        internal static class Patch_SaveGame
        {
            private static bool Prefix(int saveSlot, Action<bool> ogCallback, bool withAutoSave, AutoSaveName autoSaveName)
            {
                if (ModConfig.SaveGame.Value)
                {
                    return true;
                }
                ogCallback?.Invoke(true);
                return false;
            }
        }

    }
}