using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http.Headers;
using HutongGames.PlayMaker;
using TeamCherry.Localization;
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


        InventoryItemCollectable CreateCollectableItemStatesClone(string orig_name, string new_name, Transform parent)
        {
            var dresses = CollectableItemManager.GetItemByName(orig_name) as CollectableItemStates;
            var new_dress = ScriptableObject.Instantiate(dresses);
            var collectable = Instantiate(Manager.templateItem, parent);
            collectable.name = new_name;
            if (new_dress.ExtraDescriptionSection is not null)
            {
                new_dress.extraDescriptionSection = GameObject.Instantiate(new_dress.ExtraDescriptionSection);
                PopLogger.Log(collectable.extraDesc);
                PopLogger.Log(new_dress.ExtraDescriptionSection);
                collectable.extraDesc = collectable.gameObject.GetComponent<InventoryItemExtraDescription>();
                collectable.extraDesc.ExtraDescPrefab = new_dress.ExtraDescriptionSection;
            }
            collectable.Item = new_dress;
            return collectable;
        }
        InventoryItemCollectable CreateCursedInventoryItem(string origName, string newName, string displayname, string description, Transform parent)
        {
            var wood_item = CollectableItemManager.GetItemByName(origName);
            var new_item = ScriptableObject.CreateInstance<CollectableItemBasic>();
            new_item.name = newName;
            new_item.icon = wood_item.GetIcon(CollectableItem.ReadSource.Inventory);
            new_item.displayName = new LocalisedString(wood_item.GetDisplayName(CollectableItem.ReadSource.Inventory), "Hacky");
            new_item.description = new LocalisedString(wood_item.GetDescription(CollectableItem.ReadSource.Inventory), "Hacky");
            new_item.useResponses = [];
            new_item.customInventoryDisplay = wood_item.customInventoryDisplay;
            if (displayname is not null)
                new_item.displayName = new LocalisedString(displayname, "Hacky");
            if (description is not null)
                new_item.description = new LocalisedString(description, "Hacky");
            PopLogger.Log($"Cloned new item {new_item}");
            var collectable = Instantiate(Manager.templateItem, parent);
            collectable.name = newName;
            collectable.Item = new_item;
            return collectable;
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

        void AddPromptButtons(GameObject target, InventoryItemButtonPromptDisplayList display, GlobalEnums.HeroActionButton button, string responseText, string useText = null, bool replace = true)
        {
            if (replace)
            {
                foreach (var comp in target.GetComponents<InventoryItemButtonPrompt>())
                    Destroy(comp);

                foreach (var comp in target.GetComponents<InventoryItemComboButtonPrompt>())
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

        GameObject CreateBoundOverlay()
        {
            var go = new GameObject("bound_overlay");
            var chain_sprite = Resources.FindObjectsOfTypeAll<Sprite>().First(x => x.name == "elev_chain");
            go.AddComponent<SpriteRenderer>().sprite = chain_sprite;
            return go;
        }


        Texture2D ExtractRepeatingSpriteTexture(Sprite sprite)
        {
            var src = sprite.texture;
            var rect = sprite.textureRect;
            
            // use RGBA32 to avoid BC7/4x4 block restrictions
            var tex = new Texture2D((int)rect.width, (int)rect.height, TextureFormat.RGBA32, false);

            var pixels = src.GetPixels(
                (int)rect.x,
                (int)rect.y,
                (int)rect.width,
                (int)rect.height
            );

            tex.SetPixels(pixels);
            tex.Apply();

            tex.wrapMode = TextureWrapMode.Repeat;
            return tex;
        }

        Sprite RepeatableSprite(Sprite original)
        {
            var tex = ExtractRepeatingSpriteTexture(original);
            var new_sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), original.pixelsPerUnit);
            return new_sprite;
        }

        GameObject CreateBoundChain(GameObject renderer_object, Transform parent, float length, float rotation)
        {
            var chain_sprite = Resources.FindObjectsOfTypeAll<Sprite>().First(x => x.name == "elev_chain");
            var chain_overlay = GameObject.Instantiate(renderer_object, parent);
            chain_overlay.name = "chain";
            chain_overlay.transform.SetScale2D(new Vector2(1f, 1f));
            var sr = chain_overlay.GetComponent<SpriteRenderer>();
            sr.sprite = chain_sprite;
            sr.sortingOrder = 10;
            sr.drawMode = SpriteDrawMode.Tiled;
            float originalWidth = sr.sprite.rect.width / sr.sprite.pixelsPerUnit;
            sr.size = new Vector2(originalWidth, length);

            chain_overlay.AddComponent<ScrollTexture>();
            chain_overlay.transform.localRotation = Quaternion.Euler(0f, 0f, rotation);
            return chain_overlay;
        }

        GameObject CreateBoundOverlay(GameObject renderer_object, Transform parent, float angle)
        {
            var go = new GameObject("bound_overlay");
            go.transform.position = parent.position;
            go.transform.parent = parent;
            var left_chain = CreateBoundChain(renderer_object, go.transform, 10f, angle);
            var right_chain = CreateBoundChain(renderer_object, go.transform, 10f, -angle);
            left_chain.transform.SetScale2D(new Vector2(1f, 1f));
            right_chain.transform.SetScale2D(new Vector2(1f, 1f));
            return go;
        }
        void Awake()
        {
            if (Manager is null)
            {
                Manager = gameObject.GetComponent<InventoryItemCollectableManager>();
            }
            var completion_text = transform.Find("Text Completion");
            if (completion_text is not null)
            {
                Destroy(completion_text.gameObject);
            }
            var button_prompts = gameObject.transform.Find("Button Prompts").gameObject.GetComponent<InventoryItemButtonPromptDisplayList>();
            button_prompts.transform.position -= new Vector3(0f, 1f, 0f);
            if (Needle is null)
            {
                Needle = transform.Find("Inv_Items/Needle").gameObject;
                Needle.SetActive(false);
                Needle.AddComponent<ChangeNeedleToggleAction>();
                AddPromptButtons(Needle, button_prompts, GlobalEnums.HeroActionButton.JUMP, "Toggle", replace: true);

                Needle.SetActive(true);

                var nail5 = Needle.transform.Find("Nail5").gameObject;

                CreateBoundOverlay(nail5, Needle.transform, 7.5f);
                // sr.drawMode = SpriteDrawMode.Tiled;
                // sr.size = new Vector2(sr.size.x, 10f);
                // GameObject bound_overlay = CreateBoundOverlay();
                // bound_overlay.transform.SetParent(Needle.transform);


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
                    {"Needolin", "hasNeedolin"},
                    {
                       "Toggle Cloak", nameof(PlayerData.instance.hasDoubleJump)
                    },
                };

                var spool_group = NeedleShift.transform.Find("Spool Group/Radial Layout")?.gameObject;
                var big_spool = NeedleShift.transform.Find("Spool Group/Spool");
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
                        if (ob_name == "Eva Heal")
                        {
                            Destroy(spool_item);
                        }
                        spool_item.SetActive(true);
                        PopLogger.Log($"Found {spool_item}");
                        var ability_toggle_comp = spool_item.AddComponent<AbilityToggleAction>();
                        ability_toggle_comp.sprite = spool_item.GetComponent<SpriteRenderer>();
                        ability_toggle_comp.abilityBoolName = player_data_bool;
                        AddPromptButtons(spool_item, button_prompts, GlobalEnums.HeroActionButton.JUMP, "Toggle");
                    }
                    // Create faydownbloack and special curse
                    //var collectable = GameObject.Instantiate(, spool_group.transform.position + new Vector3(0, 5f, 0), Quaternion.identity, spool_group.transform.parent);
                    // var cloak = GameObject.Find("Equipment/Toggle Cloak")?.transform;
                    // cloak.parent = spool_group.transform;
                    var cloak = CreateCollectableItemStatesClone("Dresses", "Toggle Cloak", spool_group.transform);
                    cloak.buttonPromptDisplay = null;
                    cloak.transform.SetScale2D(new Vector2(0.75f, 0.75f));
                    cloak.gameObject.SetActive(true);

                    cloak.gameObject.AddComponent<ChangeCloakToggleAction>();
                    AddPromptButtons(cloak.gameObject, button_prompts, GlobalEnums.HeroActionButton.JUMP, "Toggle");


                    var tools = CreateCollectableItemStatesClone("Tool Pouch&Kit Inv", "Toggle Tools", spool_group.transform);
                    tools.buttonPromptDisplay = null;
                    tools.transform.SetScale2D(new Vector2(0.75f, 0.75f));
                    tools.gameObject.SetActive(true);

                    tools.gameObject.AddComponent<ChangeToolsAction>();
                    AddPromptButtons(tools.gameObject, button_prompts, GlobalEnums.HeroActionButton.DASH, "Toggle Capacity");
                    AddPromptButtons(tools.gameObject, button_prompts, GlobalEnums.HeroActionButton.JUMP, "Toggle Damage", replace: false);

                    var curse = CreateCursedInventoryItem("Wood Witch Item", "Toggle Curse", "Toggle Curse", "Set cursed mode.", spool_group.transform.parent);
                    curse.buttonPromptDisplay = null;
                    curse.gameObject.AddComponent<SetCursedAction>();
                    AddPromptButtons(curse.gameObject, button_prompts, GlobalEnums.HeroActionButton.JUMP, "Toggle");

                    curse.buttonPromptDisplay = null;
                    curse.transform.position = big_spool.position;
                    curse.transform.SetScale2D(new Vector2(0.90f, 0.90f));
                    curse.gameObject.SetActive(true);

                    spool_group.GetComponent<RadialLayoutUI>().UpdatePositions();

                    if (big_spool is not null)
                    {
                        Destroy(big_spool.gameObject);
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

        }

        void OnEnable()
        {
            Cursor?.ResetClampedPos();
        }
    }

}