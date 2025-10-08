using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityExplorer;

namespace PantheonOfPharloom
{
    public class BossRushUIController : MonoBehaviour
    {
        public PlayMakerFSM InventoryProxyFSM;

        private InventoryCursor Cursor;

        private GameObject Needle;

        private GameObject NeedleShift;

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
            if (!acceptInput)
                return;
            if (Input.GetKeyDown(KeyCode.X))
            {
                if (Manager.CurrentSelected.TryGetComponent<ToggleAction>(out var toggleAction))
                {
                    acceptInput = false;
                    StartCoroutine(UIUpdateWrapper(toggleAction.Toggle()));
                }
            }
        }

        void AddOrReplacePromptButtons(GameObject target, GlobalEnums.HeroActionButton button, string responseText, string useText = null, InventoryItemButtonPromptDisplayList list = null)
        {
            InventoryItemButtonPrompt[] comps = new InventoryItemButtonPrompt[0];
            if (list is null)
            {
                comps = target.GetComponents<InventoryItemButtonPrompt>();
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
            new_prompt.display = list ?? comps[0].display;

            foreach (var comp in comps)
                Destroy(comp);
        }
        void Awake()
        {
            var button_prompts = gameObject.transform.Find("Button Prompts").gameObject.GetComponent<InventoryItemButtonPromptDisplayList>;
            if (Needle is null)
            {
                Needle = transform.Find("Inv_Items/Needle").gameObject;
                Needle.SetActive(false);
                Needle.AddComponent<ChangeNeedleToggleAction>();
                AddOrReplacePromptButtons(Needle, GlobalEnums.HeroActionButton.JUMP, "Toggle");

                Needle.SetActive(true);

                ExplorerCore.Log($"Patched needle {Needle}");

                NeedleShift = transform.Find("Inv_Items/Needle Shift").gameObject;

                Destroy(NeedleShift.transform.Find("Shards").gameObject);
                Destroy(NeedleShift.transform.Find("Geo").gameObject);
                ExplorerCore.Log($"Patched needle shift {NeedleShift}");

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