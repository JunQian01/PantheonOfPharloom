using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using HutongGames.PlayMaker;
using UnityEngine;
using UnityEngine.UI;


namespace PantheonOfPharloom
{
    public class BossRushUIController : MonoBehaviour
    {
        public PlayMakerFSM InventoryProxyFSM;

        private InventoryCursor Cursor;

        private GameObject Needle;

        private GameObject NeedleShift;

        private GameObject _actButtonsParent;

        private InventoryItemCollectableManager Manager;


        void CreateBoundOverlay(Transform parent)
        {
            // var go = new GameObject("bound_overlay");
            // var spine = go.AddComponent<BlackThreadStrand>();
            // spine.spinePrefabs = 
        }
        void SetLayerRecursively(GameObject obj, int layer)
        {
            obj.layer = layer;
            foreach (Transform child in obj.transform)
                SetLayerRecursively(child.gameObject, layer);
        }

        private bool acceptInput = true;

        IEnumerator UIUpdateWrapper(IEnumerator other)
        {
            yield return other;
            Manager.SetDisplay(Manager.CurrentSelected);
            acceptInput = true;
        }
        void Update()
        {
            if (!acceptInput || !BossRushController.Instance.AllowUI)
                return;
            if (GameManager.instance.inputHandler.inputActions.Jump.WasPressed)
            {
                if (Manager.CurrentSelected.TryGetComponent<ToggleAction>(out var toggleAction))
                {
                    if (toggleAction.CloseUI)
                    {
                        gameObject.transform.parent.gameObject.GetComponent<InventoryUIController>().DisableUI();
                        GameManager.instance.inputHandler.inputActions.Jump.ClearInputState();
                    }
                    acceptInput = false;
                    GameManager.instance.StartCoroutine(UIUpdateWrapper(toggleAction.Toggle()));
                }
            }
            else if (GameManager.instance.inputHandler.inputActions.Dash.WasPressed)
            {
                if (Manager.CurrentSelected.TryGetComponent<ToggleAction>(out var toggleAction))
                {
                    acceptInput = false;
                    GameManager.instance.StartCoroutine(UIUpdateWrapper(toggleAction.Extra()));
                }
            }
        }

        void AddPromptButtons(GameObject target, InventoryItemButtonPromptDisplayList display, GlobalEnums.HeroActionButton button, string responseText, string useText = null, bool replace = false)
        {
            if (replace)
            {
                foreach (var comp in target.GetComponents<InventoryItemButtonPrompt>())
                    Destroy(comp);
            }

            var new_prompt = target.AddComponent<InventoryItemButtonPrompt>();
            new_prompt.hasSeenPdBool = "";
            new_prompt.appearCondition = new PlayerDataTest();
            new_prompt.data = new InventoryItemButtonPromptData
            {
                Action = button,
                ResponseText = new TeamCherry.Localization.LocalisedString(responseText, "Hacky"),
                IsMenuButton = false,
            };
            if (useText is not null)
                new_prompt.data.UseText = new TeamCherry.Localization.LocalisedString(useText, "Hacky");
            new_prompt.display = display;
        }
        void Awake()
        {
            var button_prompts = gameObject.transform.Find("Button Prompts").gameObject.GetComponent<InventoryItemButtonPromptDisplayList>();
            if (Needle is null)
            {
                Needle = transform.Find("Inv_Items/Needle").gameObject;
                Needle.SetActive(false);
                Needle.AddComponent<ChangeNeedleToggleAction>();
                AddPromptButtons(Needle, button_prompts, GlobalEnums.HeroActionButton.JUMP, "Toggle", replace: true);

                Needle.SetActive(true);

                PopLogger.Log($"Patched needle {Needle}");

                NeedleShift = transform.Find("Inv_Items/Needle Shift").gameObject;
                NeedleShift.SetActive(false);

                Destroy(NeedleShift.transform.Find("Shards").gameObject);
                Destroy(NeedleShift.transform.Find("Geo").gameObject);

                Dictionary<string, string> display_to_playerBool = new Dictionary<string, string>()
                {
                    {"Sprint", "hasDash"},
                    {"Harpoon Dash", "hasHarpoonDash"},
                    {"Eva Heal", "HasBoundCrestUpgrader"},
                    {"Super Jump", "hasSuperJump"},
                    {"Wall Jump", "hasWalljump"},
                    {"Needolin", "hasNeedolin"}
                };

                var spool_group = NeedleShift.transform.Find("Spool Group/Radial Layout")?.gameObject;
                if (spool_group is not null)
                {
                    PopLogger.Log("Found spool_group");
                    foreach (var (ob_name, player_data_bool) in display_to_playerBool)
                    {
                        var spool_item = spool_group.transform.Find(ob_name)?.gameObject;
                        if (spool_item is null)
                        {
                            continue;
                        }
                        PopLogger.Log($"Found {spool_item}");
                        var ability_toggle_comp = spool_item.AddComponent<AbilityToggleAction>();
                        ability_toggle_comp.abilityBoolName = player_data_bool;
                        AddPromptButtons(spool_item, button_prompts, GlobalEnums.HeroActionButton.JUMP, "Toggle");
                    }
                }

                PopLogger.Log($"Patched needle shift {NeedleShift}");
                NeedleShift.SetActive(true);

                // var spine_coil = PantheonOfPharloom.PreloadedObjects["black_thread"];
                // if (spine_coil != null)
                // {

                //     var spine_coil_instance = GameObject.Instantiate(spine_coil);
                //     DontDestroyOnLoad(spine_coil_instance);
                //     //int layer = LayerMask.NameToLayer("UI");
                //     //SetLayerRecursively(spine_coil_instance, layer); 
                //     //Destroy(spine_coil_instance.GetComponent<BlackThreadStrand>());
                //     // var animator = spine_coil_instance.GetComponent<Animator>();
                //     // animator.updateMode = AnimatorUpdateMode.UnscaledTime;
                //     // spine_coil.transform.localPosition = Vector3.zero;
                //     // spine_coil_instance.transform.SetScaleY(1);
                //     // spine_coil_instance.SetActive(true);
                //     // animator.Play(BlackThreadStrand._rageStartAnim, 0, 0f);

                // }
            }

            if (_actButtonsParent is null)
            {
                _actButtonsParent = transform.Find("Act Buttons(Clone)").gameObject;

                for (int i = 0; i < _actButtonsParent.transform.childCount; i++)
                {
                    var child_go = _actButtonsParent.transform.GetChild(i).gameObject;
                    child_go.SetActive(false);
                    child_go.AddComponent<PantheonChallengeAction>().pantheonType = (PantheonType)i;
                    AddPromptButtons(child_go, button_prompts, GlobalEnums.HeroActionButton.JUMP, "Begin");
                    PopLogger.Log($"Added component to {child_go}");
                    child_go.SetActive(true);
                }
            }
            // add shit to the button


            if (Cursor is null)
            {
                var cursor_go = transform.Find("Cursor").gameObject;
                cursor_go.SetActive(true);
                Cursor = cursor_go.GetComponent<InventoryCursor>();
            }
            if (InventoryProxyFSM is null)
            {
                InventoryProxyFSM = gameObject.LocateMyFSM("Inventory Proxy");
                PantheonOfPharloom.PatchInventoryProxy(transform.parent.gameObject.GetComponent<InventoryUIController>(), InventoryProxyFSM);

            }
            if (Manager is null)
            {
                Manager = gameObject.GetComponent<InventoryItemCollectableManager>();
            }

        }

        void OnEnable()
        {
            Cursor?.ResetClampedPos();
        }
    }

}