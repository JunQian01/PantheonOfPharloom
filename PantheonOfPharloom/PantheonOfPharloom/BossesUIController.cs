using System;
using System.Collections;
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

            var scene_info = info.Encounters[encounter].SceneInfo;
            info.Encounters[encounter].OnEnter?.Invoke();
            GameManager.instance.BeginSceneTransition(scene_info);
        }


        void OnDisable()
        {
            _state = UIState.BossSelection;
        }
        void Destroy()
        {
            BossItemSelected -= OnBossItemSelected;
        }

        void Awake()
        {
            if (Cursor == null)
            {
                Cursor = transform.Find("Cursor").gameObject.GetComponent<InventoryCursor>();
            }
            if (ChallengeButtonList == null)
            {
                ChallengeButtonList = GameObject.Find("Challenge Buttons(Clone)").gameObject.GetComponent<SelectableButtonList>();
                ChallengeButtonList.InventoryCursor = Cursor;
            }
            if (InventoryProxyFSM == null)
            {
                InventoryProxyFSM = gameObject.LocateMyFSM("Inventory Proxy");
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

            if (BossRegistry.HasSecondEncounter(selected_entry.Record.name))
            {
                challenge_button1.transform.Find(TEXT_PATH).gameObject.GetComponent<TextMeshPro>().SetText($"{selected_entry.DisplayName} 1");
                challenge_button2.SetActive(true);
                challenge_button2.transform.Find(TEXT_PATH).gameObject.GetComponent<TextMeshPro>().SetText($"{selected_entry.DisplayName} 2");
            }
            else
            {
                challenge_button1.transform.Find(TEXT_PATH).gameObject.GetComponent<TextMeshPro>().SetText($"{selected_entry.DisplayName}");
                challenge_button2.SetActive(false);
            }
        }
    }
}