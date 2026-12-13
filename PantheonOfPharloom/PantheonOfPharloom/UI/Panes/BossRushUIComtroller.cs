using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http.Headers;
using HarmonyLib;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using TeamCherry.Localization;
using UnityEngine;
using UnityEngine.UI;
using static InventoryItemManager.SelectionDirection;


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


        InventoryItemCollectable CreateCollectableItemStatesClone(string orig_name, string new_name, Transform parent, string display_name = null, string description = null, bool addExtraDesc = true)
        {
            var dresses = CollectableItemManager.GetItemByName(orig_name) as CollectableItemStates;
            var new_dress = ScriptableObject.Instantiate(dresses);
            var collectable = Instantiate(Manager.templateItem, parent);
            collectable.name = new_name;

            if (display_name is not null && new_dress.states is not null)
            {
                // Use an indexed loop to modify the elements directly (foreach iteration variables are read-only)
                for (int i = 0; i < new_dress.states.Length; i++)
                {
                    if (display_name is not null)
                        new_dress.states[i].DisplayName = new LocalisedString(display_name, "Hacky");
                    if (description is not null)
                        new_dress.states[i].Description = new LocalisedString(description, "Hacky");
                }
            }
            if (addExtraDesc && new_dress.ExtraDescriptionSection is not null)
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


        GameObject CreateBoundChain(Transform parent, float length, float rotation, string sortingLayer = "Inventory", int sortingOrder = 10, Color? color = null)
        {
            var chain_overlay = new GameObject("chain_overlay", typeof(SpriteRenderer));
            chain_overlay.transform.position = parent.position;
            chain_overlay.transform.parent = parent;
            chain_overlay.name = "chain";
            chain_overlay.transform.SetScale2D(new Vector2(1f, 1f));
            var sr = chain_overlay.GetComponent<SpriteRenderer>();
            sr.material = new Material(Resources.FindObjectsOfTypeAll<Shader>().First(x => x.name == "Custom/ScrollTexture"));
            sr.sprite = SpriteUtil.ChainSprite;
            sr.sortingOrder = sortingOrder;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.sortingLayerName = sortingLayer;
            // sr.material = new Material(Resources.FindObjectsOfTypeAll<Shader>().First(x => x.name == "Legacy Shaders/Particles/Alpha Blended Premultiply"));
            float originalWidth = sr.sprite.rect.width / sr.sprite.pixelsPerUnit;
            sr.size = new Vector2(originalWidth, length);
            chain_overlay.AddComponent<ScrollTexture>();
            if (color.HasValue)
            {
                sr.color = color.Value;
            }
            sr.material.SetFloat("_SpeedX", 0f);
            chain_overlay.transform.localRotation = Quaternion.Euler(0f, 0f, rotation);
            chain_overlay.SetActive(true);
            return chain_overlay;
        }

        GameObject CreateBoundOverlay(Transform parent, float angle, float length, string sortingLayer = "Inventory", int sortingOrder = 10, Color? color = null)
        {
            var go = new GameObject("bound_overlay");
            go.transform.position = parent.position;
            go.transform.parent = parent;
            var left_chain = CreateBoundChain(go.transform, length, angle, sortingLayer, sortingOrder, color ?? Color.white);
            var right_chain = CreateBoundChain(go.transform, length, -angle, sortingLayer, sortingOrder, color ?? Color.white);
            left_chain.transform.SetScale2D(new Vector2(1f, 1f));
            right_chain.transform.SetScale2D(new Vector2(1f, 1f));
            go.SetActive(false);
            SetLayerRecursively(go, LayerMask.NameToLayer("UI"));
            return go;
        }

        void CreateHudBoundOverlay()
        {
            var hud = GameCameras.instance.hudCamera.transform.Find("In-game/Anchor TL/Hud Canvas Offset/Hud Canvas");
            var health = hud.Find("Health").gameObject;

            PopLogger.Log($"Found health {health}");
            foreach (var fsm in Enumerable.Range(0, health.transform.childCount).Select(i => health.transform.GetChild(i).gameObject.LocateMyFSM("health_display")))
            {
                if (fsm is null) continue;
                var go = fsm.gameObject;
                var overlay = CreateBoundOverlay(go.transform, 30f, 2f, "Over", color: Color.red);
                overlay.SetActive(false);
                overlay.transform.SetScale2D(new Vector2(0.5f, 0.5f));
            }
        }

        GameObject CreateSkillSelectable(Transform parent)
        {
            var go = new GameObject("Skill Selectable", typeof(InventorySeletableWithName));
            go.transform.parent = parent;
            var selectable = go.GetComponent<InventorySeletableWithName>();
            selectable.cursorGlow = Color.white;
            selectable.name = "Skill";
            selectable.displayName = Loc.T("Skill", "技能");
            selectable.description = Loc.T("Bind skills.", "束缚技能。");
            var renderer = go.AddComponent<SpriteRenderer>();
            SetLayerRecursively(go, LayerMask.NameToLayer("UI"));
            renderer.sortingLayerName = "Inventory";
            renderer.sprite = Resources.FindObjectsOfTypeAll<Sprite>().First(x => x.name == "S_needle_throw");

            var rect_transform = go.AddComponent<BoxCollider2D>();
            rect_transform.size = renderer.sprite.bounds.size + new Vector3(0.5f, 0.5f, 0f);
            return go;
        }

        void Start()
        {
            Manager = gameObject.GetComponent<InventoryItemCollectableManager>();
            var completion_text = transform.Find("Text Completion");
            if (completion_text is not null)
            {
                Destroy(completion_text.gameObject);
            }
            var button_prompts = gameObject.transform.Find("Button Prompts").gameObject.GetComponent<InventoryItemButtonPromptDisplayList>();
            button_prompts.transform.position -= new Vector3(0f, 1f, 0f);

            Needle = transform.Find("Inv_Items/Needle").gameObject;
            Needle.SetActive(false);
            Needle.AddComponent<ChangeNeedleToggleAction>();
            AddPromptButtons(Needle, button_prompts, GlobalEnums.HeroActionButton.DASH, Loc.T("Toggle", "切换"), replace: true);
            AddPromptButtons(Needle, button_prompts, GlobalEnums.HeroActionButton.JUMP, Loc.T("Bind", "束缚"), replace: false);
            Needle.SetActive(true);
            Needle.transform.Find("New Item Orb")?.gameObject?.SetActive(false);
            CreateBoundOverlay(Needle.transform, 7.5f, 15f).transform.SetScale2D(new Vector2(0.5f, 0.5f));

            PopLogger.Log($"Patched needle {Needle}");



            NeedleShift = transform.Find("Inv_Items/Needle Shift").gameObject;
            NeedleShift.SetActive(false);

            Destroy(NeedleShift.transform.Find("Shards").gameObject);
            Destroy(NeedleShift.transform.Find("Geo").gameObject);

            var health = NeedleShift.transform.Find("Heart Pieces").gameObject;
            AddPromptButtons(health, button_prompts, GlobalEnums.HeroActionButton.JUMP, Loc.T("Bind", "束缚"), replace: false);
            CreateBoundOverlay(health.transform, 30f, 5.7f).transform.SetScale2D(new Vector2(0.5f, 0.5f));
            health.AddComponent<HealthToggleAction>();

            var spool = NeedleShift.transform.Find("Spool Pieces").gameObject;
            AddPromptButtons(spool, button_prompts, GlobalEnums.HeroActionButton.JUMP, Loc.T("Bind", "束缚"), replace: false);
            CreateBoundOverlay(spool.transform, 30f, 4.5f).transform.SetScale2D(new Vector2(0.5f, 0.5f));
            spool.AddComponent<SilkToggleAction>();

            CreateHudBoundOverlay();



            var tools_and_skills = CreateCollectableItemStatesClone("Tool Pouch&Kit Inv", "Bind Tools and Skills", spool.transform.parent, Loc.T("Tools and Skills", "工具与技能"), Loc.T("Bind tools and skills", "束缚工具与技能"), false);
            (tools_and_skills.Item as CollectableItemStates).states[1].Test.TestGroups = [];
            tools_and_skills.transform.position = spool.transform.position - new Vector3(0f, 3.0f, 0f);
            tools_and_skills.buttonPromptDisplay = null;
            tools_and_skills.gameObject.SetActive(true);
            AddPromptButtons(tools_and_skills.gameObject, button_prompts, GlobalEnums.HeroActionButton.JUMP, Loc.T("Bind", "束缚"), replace: true);
            CreateBoundOverlay(tools_and_skills.transform, 30f, 3.6f).transform.SetScale2D(new Vector2(0.5f, 0.5f));
            tools_and_skills.gameObject.AddComponent<ToolsToggleAction>();


            var tools_and_skills_selectable = tools_and_skills.GetComponent<InventoryItemSelectableDirectional>();

            var spool_selectable = spool.GetComponent<InventoryItemSelectableDirectional>();

            tools_and_skills_selectable.Selectables = [.. spool_selectable.Selectables];
            tools_and_skills_selectable.Selectables[(int)Up] = spool_selectable;

            spool_selectable.Selectables[(int)Down] = tools_and_skills_selectable;

            var health_selectable = health.GetComponent<InventoryItemSelectableDirectional>();

            var skill_selectable = CreateSkillSelectable(health.transform.parent);
            AddPromptButtons(skill_selectable, button_prompts, GlobalEnums.HeroActionButton.JUMP, Loc.T("Bind", "束缚"), replace: true);
            CreateBoundOverlay(skill_selectable.transform, 45f, 3.6f).transform.SetScale2D(new Vector2(0.5f, 0.5f));
            skill_selectable.AddComponent<SkillToggleAction>();


            skill_selectable.transform.SetScale2D(new Vector2(1.2f, 1.2f));
            skill_selectable.transform.position = health.transform.position - new Vector3(0f, 3.0f, 0f);
            var skill_selectable_component = skill_selectable.GetComponent<InventorySeletableWithName>();
            skill_selectable_component.Selectables[(int)Left] = Needle.GetComponent<InventoryItemSelectableDirectional>();
            skill_selectable_component.Selectables[(int)Right] = tools_and_skills_selectable;
            skill_selectable_component.Selectables[(int)Up] = health_selectable;

            health_selectable.Selectables[(int)Down] = skill_selectable_component;

            tools_and_skills_selectable.Selectables[(int)Left] = skill_selectable_component;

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
            Destroy(spool_group.GetComponent<PlayerDataTestResponse>());

            var spool_group_selectable = spool_group.transform.parent.GetComponent<InventoryItemSelectableDirectional>();
            spool_group_selectable.Selectables[(int)Up] = skill_selectable_component;

            skill_selectable_component.Selectables[(int)Down] = spool_group_selectable;

            var big_spool = NeedleShift.transform.Find("Spool Group/Spool");
            if (spool_group is not null)
            {
                spool_group.transform.parent.transform.position -= new Vector3(0f, 2.8f, 0f);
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

                    spool_item.transform.Find("New Item Orb")?.gameObject?.SetActive(false);
                    spool_item.SetActive(true);
                    PopLogger.Log($"Found {spool_item}");
                    var ability_toggle_comp = spool_item.AddComponent<AbilityToggleAction>();
                    ability_toggle_comp.sprite = spool_item.GetComponent<SpriteRenderer>();
                    ability_toggle_comp.abilityBoolName = player_data_bool;
                    AddPromptButtons(spool_item, button_prompts, GlobalEnums.HeroActionButton.JUMP, Loc.T("Toggle", "切换"));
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
                AddPromptButtons(cloak.gameObject, button_prompts, GlobalEnums.HeroActionButton.JUMP, Loc.T("Toggle", "切换"));


                var tools = CreateCollectableItemStatesClone("Tool Pouch&Kit Inv", "Toggle Tools", spool_group.transform);
                tools.buttonPromptDisplay = null;
                tools.transform.SetScale2D(new Vector2(0.75f, 0.75f));
                tools.gameObject.SetActive(true);

                tools.gameObject.AddComponent<ChangeToolsAction>();
                AddPromptButtons(tools.gameObject, button_prompts, GlobalEnums.HeroActionButton.DASH, Loc.T("Toggle Capacity", "切换容量"));
                AddPromptButtons(tools.gameObject, button_prompts, GlobalEnums.HeroActionButton.JUMP, Loc.T("Toggle Damage", "切换伤害"), replace: false);

                var curse = CreateCursedInventoryItem("Wood Witch Item", "Toggle Curse", Loc.T("Toggle Curse", "切换诅咒"), Loc.T("Set cursed mode.", "设置诅咒模式。"), spool_group.transform.parent);
                curse.buttonPromptDisplay = null;
                curse.gameObject.AddComponent<SetCursedAction>();
                AddPromptButtons(curse.gameObject, button_prompts, GlobalEnums.HeroActionButton.JUMP, Loc.T("Toggle", "切换"));

                curse.buttonPromptDisplay = null;
                curse.transform.position = big_spool.position;
                curse.transform.SetScale2D(new Vector2(0.90f, 0.90f));
                curse.gameObject.SetActive(true);

                var radial = spool_group.GetComponent<RadialLayoutUI>();
                radial.counterClockwise = true;
                radial.UpdatePositions();

                if (big_spool is not null)
                {
                    Destroy(big_spool.gameObject);
                }
            }

            PopLogger.Log($"Patched needle shift {NeedleShift}");
            NeedleShift.SetActive(true);

            _actButtonsParent = transform.Find("Act Buttons(Clone)").gameObject;

            for (int i = 0; i < _actButtonsParent.transform.childCount; i++)
            {
                var child_go = _actButtonsParent.transform.GetChild(i).gameObject;
                child_go.SetActive(false);
                child_go.AddComponent<PantheonChallengeAction>().pantheonType = child_go.name switch
                {
                    "Act 1" => PantheonType.Pharloom,
                    "Act 2" => PantheonType.Citadel,
                    "Act 3" => PantheonType.Abyss,
                    "Sea of Sorrow" => PantheonType.Sorrow,
                    _ => PantheonType.Silksong
                };
                AddPromptButtons(child_go, button_prompts, GlobalEnums.HeroActionButton.JUMP, Loc.T("Begin", "开始"));
                PopLogger.Log($"Added component to {child_go}");
                child_go.SetActive(true);
            }
            // add shit to the button

            var cursor_go = transform.Find("Cursor").gameObject;
            cursor_go.SetActive(true);
            Cursor = cursor_go.GetComponent<InventoryCursor>();

            InventoryProxyFSM = gameObject.LocateMyFSM("Inventory Proxy");
            PantheonOfPharloom.PatchInventoryProxy(transform.parent.gameObject.GetComponent<InventoryUIController>(), InventoryProxyFSM);
        }

        void OnEnable()
        {
            Cursor?.ResetClampedPos();
        }
    }

}