using System;
using System.Reflection;
using InControl;
using TMProOld;
using UnityEngine;
using UnityExplorer;

namespace PantheonOfPharloom
{
    public class BossesUIController : MonoBehaviour
    {
        public Action<InventoryItemSelectable> BossItemSelected;

        public GameObject ChallengeButton1 { get; set; }
        public GameObject ChallengeButton2 { get; set; }

        private const string TEXT_PATH = "Main Quest/Group/Text Name";

        private Transform _old_target;
        
        private bool _selecting_challenge = false;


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
        void ActivateChallengeButtons()
        {
            var cursor = transform.Find("Cursor")?.gameObject;
            if (cursor == null)
            {
                ExplorerCore.Log("No cursor found");
                return;
            }

            var proxy = gameObject.LocateMyFSM("Inventory Proxy");
            proxy.enabled = false;

            var comp = cursor.GetComponent<InventoryCursor>();
            comp.ResetClampedPos();
            _old_target = comp.currentTarget;
            comp.Activate(false);
            ExplorerCore.Log($"Old donezo: {comp.skipNextLerp}");
            comp.skipNextLerp = false;
            comp.SetTarget(ChallengeButton1.transform);

            //DumpAllFsms(proxy);
        }
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.S))
            {
                if (_selecting_challenge) return;
                ActivateChallengeButtons();
                _selecting_challenge = true;
            }
            else if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                if (!_selecting_challenge) return;
                var cursor = transform.Find("Cursor")?.gameObject;
                if (cursor == null)
                {
                    ExplorerCore.Log("No cursor found");
                    return;
                }

                var comp = cursor.GetComponent<InventoryCursor>();
                if (comp.currentTarget == ChallengeButton1.transform)
                {
                    comp.SetTarget(ChallengeButton2.transform);
                }
                else
                {
                    comp.SetTarget(ChallengeButton1.transform);
                }
            }
            else if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                if (!_selecting_challenge) return;
                var cursor = transform.Find("Cursor")?.gameObject;
                if (cursor == null)
                {
                    ExplorerCore.Log("No cursor found");
                    return;
                }

                var comp = cursor.GetComponent<InventoryCursor>();
                if (comp.currentTarget == ChallengeButton1.transform)
                {
                    comp.SetTarget(ChallengeButton2.transform);
                }
                else
                {
                    comp.SetTarget(ChallengeButton1.transform);
                }
            }
            else if (InputManager.ActiveDevice.Action1.WasPressed)
            {
                if (!_selecting_challenge) return;
                var cursor = transform.Find("Cursor")?.gameObject;
                if (cursor == null)
                {
                    ExplorerCore.Log("No cursor found");
                    return;
                }

                var comp = cursor.GetComponent<InventoryCursor>();
                var selectable = comp.currentTarget.GetComponent<InventoryItemSelectable>();
                BossItemSelected?.Invoke(selectable);
                DeactivateChallengeButtons();
                _selecting_challenge = false;
            }
            else if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (!_selecting_challenge) return;
                DeactivateChallengeButtons();
                _selecting_challenge = false;
            }
        }

        private void DeactivateChallengeButtons()
        {
            var cursor = transform.Find("Cursor")?.gameObject;
            if (cursor == null)
            {
                ExplorerCore.Log("No cursor found");
                return;
            }

            var comp = cursor.GetComponent<InventoryCursor>();
            comp.SetTarget(_old_target);

            var proxy = gameObject.LocateMyFSM("Inventory Proxy");
            proxy.enabled = true;
            proxy.SendEvent("ACTIVATE");
        }

        void OnDisable()
        {
            _selecting_challenge = false;
        }
        void Destroy()
        {
            BossItemSelected -= OnBossItemSelected;
        }

        void Awake()
        {
            BossItemSelected += OnBossItemSelected;
             //_challenge_button1 = gameObject.transform.Find("Challenge Buttons/Challenge Button 1").gameObject;
            //_challenge_button2 = gameObject.transform.Find("Challenge Buttons/Challenge Button 2").gameObject;
        }

        private void OnBossItemSelected(InventoryItemSelectable selectable)
        {
            if (selectable == null) return;
            JournalEntryItem selected_entry = selectable as JournalEntryItem;
            ExplorerCore.Log($"Selected boss: {selected_entry.name}");


            if (BossRegistry.HasSecondEncounter(selected_entry.Record.name))
            {
                ChallengeButton1.transform.Find(TEXT_PATH).gameObject.GetComponent<TextMeshPro>().SetText($"{selected_entry.DisplayName} 1");
                ChallengeButton2.SetActive(true);
                ChallengeButton2.transform.Find(TEXT_PATH).gameObject.GetComponent<TextMeshPro>().SetText($"{selected_entry.DisplayName} 2");
            }
            else
            {
                ChallengeButton1.transform.Find(TEXT_PATH).gameObject.GetComponent<TextMeshPro>().SetText($"{selected_entry.DisplayName}");
                ChallengeButton2.SetActive(false);
            }
        }
    }
}