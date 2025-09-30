using System;
using TMProOld;
using UnityEngine;
using UnityExplorer;

namespace PantheonOfPharloom
{
    public class BossesUIController : MonoBehaviour
    {
        public Action<InventoryItemSelectable> BossItemSelected;

        private GameObject _challenge_button1;
        private GameObject _challenge_button2;

        private const string TEXT_PATH = "Main Quest/Group/Text Name";

        void Destroy()
        {
            BossItemSelected -= OnBossItemSelected;
        }

        void Awake()
        {
            BossItemSelected += OnBossItemSelected;
             _challenge_button1 = transform.Find("Challenge Buttons/Challenge Button 1").gameObject;
            _challenge_button2 = transform.Find("Challenge Buttons/Challenge Button 2").gameObject;
        }

        private void OnBossItemSelected(InventoryItemSelectable selectable)
        {
            ExplorerCore.Log("OnBossItemSelected called");
            if (selectable == null) return;
            ExplorerCore.Log($"Selected: {selectable}");
            JournalEntryItem selected_entry = selectable as JournalEntryItem;
            ExplorerCore.Log($"Selected boss: {selected_entry.name}");


            if (BossRegistry.HasSecondEncounter(selected_entry.name))
            {
                _challenge_button1.transform.Find(TEXT_PATH).gameObject.GetComponent<TextMeshPro>().text = $"{selected_entry.DisplayName} 1";
                _challenge_button2.transform.Find(TEXT_PATH).gameObject.GetComponent<TextMeshPro>().text = $"{selected_entry.DisplayName} 2";
                _challenge_button2.SetActive(true);
            }
            else
            {
                _challenge_button1.transform.Find(TEXT_PATH).gameObject.GetComponent<TextMeshPro>().text = $"{selected_entry.DisplayName}";
            }
        }
    }
}