using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using GlobalEnums;
using GlobalSettings;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using InControl;
using TeamCherry.Localization;
using TMProOld;
using UnityEngine;
using UnityEngine.UI;


namespace PantheonOfPharloom
{
    public class BossesUIController : MonoBehaviour
    {
        enum UIState
        {
            BossSelection,
            Challenge
        }
        public Action<InventoryItemSelectable> BossItemSelected;

        public SelectableButtonList ChallengeButtonList;
        private const string TEXT_PATH = "Main Quest/Group/Text Name";

        private Transform _old_target;

        private UIState _state = UIState.BossSelection;

        private InventoryCursor Cursor;

        private PlayMakerFSM InventoryProxyFSM;

        public JournalEntryItem SelectedBoss { get; private set; } = null;


        private GameObject _fightButton;
        private GameObject _selectButton;
        private GameObject _cancelButton;

        private GameObject _difficultyButton;
        private Dictionary<(string, int), ChallengeMode> _modes = new();

        private JournalItemManager _manager;

        void ActivateChallengeButtons()
        {
            _old_target = Cursor.currentTarget;
            ChallengeButtonList.enabled = true;
            ChallengeButtonList.Select();
            InventoryProxyFSM.enabled = false;

            _fightButton.SetActive(true);
            _cancelButton.SetActive(true);
            _selectButton.SetActive(false);
            _difficultyButton.SetActive(true);
        }

        private void DeactivateChallengeButtons()
        {
            Cursor.SetTarget(_old_target);
            InventoryProxyFSM.enabled = true;
            ChallengeButtonList.enabled = false;
            InventoryProxyFSM.SendEvent("ACTIVATE");


            _fightButton.SetActive(false);
            _cancelButton.SetActive(false);
            _difficultyButton.SetActive(false);
            _selectButton.SetActive(true);
        }

        void PlayMoveSound()
        {
            _manager.PlayMoveSound();
        }

        void PlayConfirm()
        {
            AudioUtil.UIConfirm.PlayUI(transform);
        }
        public static void DumpAllFsms(PlayMakerFSM fsm)
        {
            PopLogger.Log($"--- FSM: {fsm.FsmName} on {fsm.gameObject.name} ---");

            foreach (var state in fsm.FsmStates)
            {
                PopLogger.Log($"State: {state.Name}");

                // Dump actions
                if (state.Actions != null && state.Actions.Length > 0)
                {
                    for (int i = 0; i < state.Actions.Length; i++)
                    {
                        var action = state.Actions[i];
                        if (action == null) continue;

                        PopLogger.Log($"  Action {i}: {action.GetType().Name}");

                        // Dump fields
                        var fields = action.GetType().GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        foreach (var f in fields)
                        {
                            object value;
                            try
                            {
                                value = f.GetValue(action);
                                value = ResolveFsmValue(value);
                            }
                            catch
                            {
                                value = "<error>";
                            }

                            PopLogger.Log($"    Field: {f.Name} = {value}");
                        }

                        // Dump properties
                        var props = action.GetType().GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        foreach (var p in props)
                        {
                            if (!p.CanRead) continue;

                            object value;
                            try
                            {
                                value = p.GetValue(action);
                                value = ResolveFsmValue(value);
                            }
                            catch
                            {
                                value = "<error>";
                            }

                            PopLogger.Log($"    Property: {p.Name} = {value}");
                        }
                    }
                }

                // Dump transitions
                if (state.Transitions != null)
                {
                    foreach (var t in state.Transitions)
                    {
                        PopLogger.Log($"  Transition -> {t.ToState} on event {t.EventName}");
                    }
                }
            }
        }

        // Helper method to resolve PlayMaker variable wrappers
        private static object ResolveFsmValue(object value)
        {
            if (value == null)
                return "null";

            switch (value)
            {
                case HutongGames.PlayMaker.FsmGameObject fsmGo:
                    return fsmGo.Value != null ? fsmGo.Value.name : "null (FsmGameObject)";
                case HutongGames.PlayMaker.FsmOwnerDefault fsmOwner:
                    return fsmOwner.GameObject != null
                        ? fsmOwner.GameObject.Value != null ? fsmOwner.GameObject.Value.name : "null (Owner GameObject)"
                        : "null (FsmOwnerDefault)";
                default:
                    return value;
            }
        }

        void BossConfirmed()
        {
            switch (_state)
            {
                case UIState.BossSelection:
                    if (SelectedBoss?.Record?.IsVisible is false) return;
                    ActivateChallengeButtons();
                    _state = UIState.Challenge;
                    break;
            }
        }


        void Update()
        {
            if (!BossRushController.Instance.AllowUI)
            {
                return;
            }

            if (GameManager.instance.inputHandler.inputActions.MenuCancel.WasPressed)
            {
                OnDisable();
            }
            else if (GameManager.instance.inputHandler.inputActions.Jump.WasPressed)
            {
                if (_state == UIState.Challenge)
                {
                    var selected_button = ChallengeButtonList.SelectedButton;

                    if (selected_button != null && SelectedBoss != null)
                    {
                        PlayConfirm();
                        var mode = GetModeFromBossRecord(SelectedBoss, ChallengeButtonList.SelectedIndex);
                        var boss_enounter_info = BossRegistry.BossInfoByName[SelectedBoss.Record.name];
                        GameManager.instance.StartCoroutine(TransitionToChallenge(boss_enounter_info, ChallengeButtonList.SelectedIndex, mode));
                        DeactivateChallengeButtons();
                        _state = UIState.BossSelection;

                        // figure out a better way to do this
                        GameManager.instance.inputHandler.inputActions.Jump.ClearInputState();

                        gameObject.transform.parent.gameObject.GetComponent<InventoryUIController>().DisableUI();
                    }
                }
            }
            else if (GameManager.instance.inputHandler.inputActions.Left.WasPressed)
            {
                ToggleDiffculty(false);
            }
            else if (GameManager.instance.inputHandler.inputActions.Right.WasPressed)
            {
                ToggleDiffculty(true);
            }
        }

        void ToggleDiffculty(bool right)
        {
            if (_state == UIState.Challenge)
            {
                var selected_button = ChallengeButtonList.SelectedButton;

                if (selected_button != null && SelectedBoss != null)
                {
                    AudioUtil.UISimpleToggle.PlayUI(transform);
                    var key = (SelectedBoss.Record.name, ChallengeButtonList.SelectedIndex);
                    if (!_modes.TryGetValue(key, out var val))
                    {
                        val = ChallengeMode.Normal;
                        _modes[key] = val;
                    }
                    _modes[key] = right ? ChallengeButton.NextDifficulty(val) : ChallengeButton.PreviousDifficulty(val);
                    selected_button.GetComponent<ChallengeButton>().SetMode(_modes[key]);
                }
            }
        }

        IEnumerator TransitionToChallenge(BossInfo info, int encounter, ChallengeMode mode)
        {
            yield return new WaitForEndOfFrame();

            switch (mode)
            {
                case ChallengeMode.Normal:
                    BossRushController.SetupNewSequence([info.Encounters[encounter]], true);
                    break;
                case ChallengeMode.DoubleDamage:
                    BossRushController.SetupNewSequence([info.Encounters[encounter]], true, beforeEncounter: () => Hooks.DoubleDamage.Enable(), cleanup: () => Hooks.DoubleDamage.Disable());
                    break;
                case ChallengeMode.Hitless:
                    BossRushController.SetupNewSequence([info.Encounters[encounter]], true, beforeEncounter: () => Hooks.InfiniteDamage.Enable(), cleanup: () => Hooks.InfiniteDamage.Disable());
                    break;
            }
        }


        void OnEnable()
        {
            Cursor?.ResetClampedPos();
        }

        void OnDisable()
        {
            switch (_state)
            {
                case UIState.BossSelection:
                    break;
                case UIState.Challenge:
                    DeactivateChallengeButtons();
                    _state = UIState.BossSelection;
                    break;
            }
        }
        void Destroy()
        {
            BossItemSelected -= OnBossItemSelected;
        }


        GameObject CreateHorizontalButtonGroup(string name)
        {
            var group = new GameObject(name);
            var layout = group.AddComponent<ChildArranger>();
            layout.spacing = 2f;
            layout.arrangeOnStart = false;
            return group;
        }

        GameObject CreateUiButton(GameObject go, GameObject parent, Platform.MenuActions action, string label, Vector3? position = null)
        {
            var new_ui_button = position.HasValue ? GameObject.Instantiate(go, position.Value, Quaternion.identity, parent.transform) : GameObject.Instantiate(go, parent.transform);
            new_ui_button.SetActive(false);
            var icon = new_ui_button.transform.Find("ActionButtonIcon").GetComponent<MenuButtonIcon>();
            icon.menuAction = action;
            var text = new_ui_button.transform.Find("Text").gameObject;
            Destroy(text.GetComponent<SetTextMeshProGameText>());
            text.GetComponent<TextMeshPro>().text = label;
            return new_ui_button;
        }

        void CustomShow(InventoryItemComboButtonPromptDisplay display, HeroActionButton action1, HeroActionButton action2, LocalisedString text)
        {
            display.parentWithModifier.SetActive(true);
            display.parentWithModifier.transform.Find("Plus Text").gameObject.SetActive(false);
            display.parentWithoutModifier.SetActive(true);
            display.modifierUp.SetActive(false);
            display.modifierDown.SetActive(false);

            display.actionButtonWithoutModifier.SetAction(action1);
            display.actionButtonWithModifier.SetAction(action2);

            var comp = display.modifierHoldPrompt.GetComponent<SetTextMeshProGameText>();
            if (comp is not null)
            {
                comp.Text = text;
            }
            display.modifierHoldPrompt.transform.position += new Vector3(0.5f, 0, 0);
            display.promptText.gameObject.SetActive(false);
        }

        void Start()
        {
            _manager = gameObject.GetComponent<JournalItemManager>();
            if (Cursor == null)
            {
                var cursor_go = transform.Find("Cursor").gameObject;
                cursor_go.SetActive(true);
                Cursor = cursor_go.GetComponent<InventoryCursor>();
            }
            if (ChallengeButtonList == null)
            {
                ChallengeButtonList = GameObject.Find("Challenge Buttons(Clone)").gameObject.GetComponent<SelectableButtonList>();
                ChallengeButtonList.InventoryCursor = Cursor;

                foreach (var button in ChallengeButtonList.Buttons)
                {
                    button.AddComponent<ChallengeButton>();
                }

                ChallengeButtonList.ButtonSelected += () => { PlayMoveSound(); };
            }
            if (InventoryProxyFSM == null)
            {
                InventoryProxyFSM = gameObject.LocateMyFSM("Inventory Proxy");
                PantheonOfPharloom.PatchInventoryProxy(transform.parent.gameObject.GetComponent<InventoryUIController>(), InventoryProxyFSM);

                var confirm_state = InventoryProxyFSM.GetState("CONFIRM");
                confirm_state.Actions = [];
                confirm_state.InsertMethod(0, BossConfirmed);
                InventoryProxyFSM.GetState("Confirm Released").Actions = [];
            }

            var button_template = transform.Find("Next Action").gameObject;
            button_template.SetActive(false);

            var horizontal_group = GameObject.Instantiate(CreateHorizontalButtonGroup("Help Buttons"), button_template.transform.position, Quaternion.identity, transform);
            _fightButton = CreateUiButton(button_template, horizontal_group, Platform.MenuActions.Submit, Loc.T("Fight", "战斗"));
            _cancelButton = CreateUiButton(button_template, horizontal_group, Platform.MenuActions.None, Loc.T("Back", "返回"));

            var combo_template = Resources.FindObjectsOfTypeAll<InventoryItemButtonPromptDisplayList>().FirstOrDefault();
            if (combo_template is not null)
            {
                // TODO; figure out why tf this dont work
                _difficultyButton = GameObject.Instantiate(combo_template.promptTemplateCombo.gameObject, horizontal_group.transform.parent);
                _difficultyButton.transform.position = horizontal_group.transform.position + new Vector3(6f, -9.8f);
                var combo_prompt = _difficultyButton.GetComponent<InventoryItemComboButtonPromptDisplay>();
                CustomShow(combo_prompt, HeroActionButton.LEFT, HeroActionButton.RIGHT, new LocalisedString(Loc.T("Difficulty", "难度"), "Hacky"));
            }
            _selectButton = CreateUiButton(button_template, gameObject, Platform.MenuActions.Submit, Loc.T("Select", "选择"), button_template.transform.position);
            horizontal_group.GetComponent<ChildArranger>().ArrangeChildrenHorizontal();

            _selectButton.SetActive(true);

            BossItemSelected += OnBossItemSelected;
            //_challenge_button1 = gameObject.transform.Find("Challenge Buttons/Challenge Button 1").gameObject;
            //_challenge_button2 = gameObject.transform.Find("Challenge Buttons/Challenge Button 2").gameObject;
        }

        private ChallengeMode GetModeFromBossRecord(JournalEntryItem item, int index)
        {
            var key = (item.Record.name, index);
            if (!_modes.TryGetValue(key, out var val))
            {
                val = ChallengeMode.Normal;
                _modes[key] = val;
            }
            return val;
        }


        private void OnBossItemSelected(InventoryItemSelectable selectable)
        {
            if (selectable == null) return;
            JournalEntryItem selected_entry = selectable as JournalEntryItem;
            PopLogger.Log($"Selected boss: {selected_entry.name}");

#if DEBUG
            selected_entry.Record.isAlwaysUnlocked = true;
#endif

            SelectedBoss = selected_entry;
            var challenge_button1 = ChallengeButtonList.Buttons[0];
            var challenge_button2 = ChallengeButtonList.Buttons[1];


            var active_val = selected_entry.Record.IsVisible;
            if (BossRegistry.HasSecondEncounter(selected_entry.Record.name))
            {
                challenge_button1.transform.Find(TEXT_PATH).gameObject.GetComponent<TextMeshPro>().SetText($"{selected_entry.DisplayName} 1");
                challenge_button2.transform.Find(TEXT_PATH).gameObject.GetComponent<TextMeshPro>().SetText($"{selected_entry.DisplayName} 2");

                var (completed1, completed2) = BossRegistry.GetMultipleEncounterInfo(selected_entry.Record.name);
                challenge_button1.SetActive(completed1);
                challenge_button2.SetActive(completed2);
#if DEBUG
                challenge_button1.SetActive(true);
                challenge_button2.SetActive(true);
#endif
            }
            else
            {
                challenge_button1.transform.Find(TEXT_PATH).gameObject.GetComponent<TextMeshPro>().SetText($"{selected_entry.DisplayName}");
                challenge_button1.SetActive(active_val);
                challenge_button2.SetActive(false);
#if DEBUG
                challenge_button1.SetActive(true);
#endif
            }
            challenge_button1.GetComponent<ChallengeButton>().SetMode(GetModeFromBossRecord(SelectedBoss, 0));
            challenge_button2.GetComponent<ChallengeButton>().SetMode(GetModeFromBossRecord(SelectedBoss, 1));
        }
    }
}