using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HutongGames.PlayMaker.Actions;
using InControl;
using TMProOld;
using UnityEngine;
using UnityExplorer;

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

        void ActivateChallengeButtons()
        {
            _old_target = Cursor.currentTarget;
            ChallengeButtonList.enabled = true;
            ChallengeButtonList.Select(0);
            InventoryProxyFSM.enabled = false;
        }

        private void DeactivateChallengeButtons()
        {
            Cursor.SetTarget(_old_target);
            InventoryProxyFSM.enabled = true;
            ChallengeButtonList.enabled = false;
            InventoryProxyFSM.SendEvent("ACTIVATE");
        }

         public static void DumpAllFsms(PlayMakerFSM fsm)
    {
            ExplorerCore.Log($"--- FSM: {fsm.FsmName} on {fsm.gameObject.name} ---");
            foreach (var state in fsm.FsmStates)
            {
                ExplorerCore.Log($"State: {state.Name}");

                // Dump actions
                if (state.Actions != null && state.Actions.Length > 0)
                {
                    for (int i = 0; i < state.Actions.Length; i++)
                    {
                        var action = state.Actions[i];
                        if (action == null) continue;

                        ExplorerCore.Log($"  Action {i}: {action.GetType().Name}");

                        // Dump fields
                        var fields = action.GetType().GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        foreach (var f in fields)
                        {
                            object value;
                            try { value = f.GetValue(action); } catch { value = "<error>"; }
                            ExplorerCore.Log($"    Field: {f.Name} = {value}");
                        }

                        // Dump properties
                        var props = action.GetType().GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        foreach (var p in props)
                        {
                            if (!p.CanRead) continue;
                            object value;
                            try { value = p.GetValue(action); } catch { value = "<error>"; }
                            ExplorerCore.Log($"    Property: {p.Name} = {value}");
                        }
                    }
                }

                // Dump transitions
                if (state.Transitions != null)
                {
                    foreach (var t in state.Transitions)
                    {
                        ExplorerCore.Log($"  Transition -> {t.ToState} on event {t.EventName}");
                    }
                }
            }
    }
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.S))
            {
                switch (_state)
                {
                    case UIState.BossSelection:
                        ActivateChallengeButtons();
                        _state = UIState.Challenge;
                        break;
                    case UIState.Challenge:
                        DeactivateChallengeButtons();
                        _state = UIState.BossSelection;
                        break;
                }
            }
            else if (Input.GetKeyDown(KeyCode.Escape))
            {
                OnDisable();
            }

            if (Input.GetKeyDown(KeyCode.X) || Input.GetKeyDown(KeyCode.Return))
            {
                if (_state == UIState.Challenge)
                {
                    var selected_button = ChallengeButtonList.SelectedButton;

                    if (selected_button != null && SelectedBoss != null)
                    {
                        var boss_enounter_info = BossRegistry.BossInfoByName[SelectedBoss.Record.name];
                        GameManager.instance.StartCoroutine(TransitionToChallenge(boss_enounter_info, ChallengeButtonList.SelectedIndex));
                        DeactivateChallengeButtons();
                        _state = UIState.BossSelection;
                        gameObject.transform.parent.gameObject.GetComponent<InventoryUIController>().DisableUI();
                    }
                }
            }
        }

        IEnumerator TransitionToChallenge(BossInfo info, int encounter)
        {
            yield return new WaitForEndOfFrame();
            BossRushController.SetupNewSequence(new (){info.Encounters[encounter]}, true);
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

        void Awake()
        {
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
            }
            if (InventoryProxyFSM == null)
            {
                InventoryProxyFSM = gameObject.LocateMyFSM("Inventory Proxy");
                PantheonOfPharloom.PatchInventoryProxy(transform.parent.gameObject.GetComponent<InventoryUIController>(), InventoryProxyFSM);
            }

            if (ChallengeButtonList != null)
            {
            }
            BossItemSelected += OnBossItemSelected;
             //_challenge_button1 = gameObject.transform.Find("Challenge Buttons/Challenge Button 1").gameObject;
            //_challenge_button2 = gameObject.transform.Find("Challenge Buttons/Challenge Button 2").gameObject;
        }

        private void OnBossItemSelected(InventoryItemSelectable selectable)
        {
            if (selectable == null) return;
            JournalEntryItem selected_entry = selectable as JournalEntryItem;
            ExplorerCore.Log($"Selected boss: {selected_entry.name}");

            SelectedBoss = selected_entry;
            var challenge_button1 = ChallengeButtonList.Buttons[0];
            var challenge_button2 = ChallengeButtonList.Buttons[1];

            foreach (var button in ChallengeButtonList.Buttons)
            {
                button.transform.Find("Main Quest/Group/Text Type").gameObject.GetComponent<TextMeshPro>().SetText("CHALLENGE");
            }

            var active_val = selected_entry.Record.IsVisible;
            if (BossRegistry.HasSecondEncounter(selected_entry.Record.name))
            {
                challenge_button1.transform.Find(TEXT_PATH).gameObject.GetComponent<TextMeshPro>().SetText($"{selected_entry.DisplayName} 1");
                challenge_button2.transform.Find(TEXT_PATH).gameObject.GetComponent<TextMeshPro>().SetText($"{selected_entry.DisplayName} 2");
                challenge_button1.SetActive(active_val);
                challenge_button2.SetActive(active_val);
            }
            else
            {
                challenge_button1.transform.Find(TEXT_PATH).gameObject.GetComponent<TextMeshPro>().SetText($"{selected_entry.DisplayName}");
                challenge_button1.SetActive(active_val);
                challenge_button2.SetActive(false);
            }

        }
    }
}