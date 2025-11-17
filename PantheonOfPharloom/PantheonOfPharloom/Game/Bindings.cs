using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HutongGames.PlayMaker.Actions;
using Unity.Jobs;
using UnityEngine;

namespace PantheonOfPharloom
{
    public interface IBindings
    {
        void ApplyBindings();
        void RestoreBindings();
    }

    public class HealthBindings() : IBindings
    {
        public static int BoundMax => BindingsConfig.BoundMaxHealth.Value;

        public static int BoundHealAmount => BindingsConfig.BoundHealAmount.Value;
        public bool Active { get; private set; } = false;
        private List<GameObject> _overlays = [];

        private List<GameObject> _modifiedHealthDisplays = [];
        private int _prevMaxHealth;

        private int _prevHealAmount;

        private int _prev_set_normal_value;
        private int _prev_multi_bind_first_value;
        private int _prev_multi_bind_second_value;
        public void ApplyUI()
        {
            _overlays.Clear();
            var hud = Bindings.HudCanvas;
            var health = hud.Find("Health").gameObject;

            PopLogger.Log($"Found health {health}");
            foreach (var fsm in Enumerable.Range(0, health.transform.childCount).Select(i => health.transform.GetChild(i).gameObject.LocateMyFSM("health_display")))
            {
                if (fsm is null) continue;

                var healthNumber = fsm.FsmVariables.GetFsmInt("Health Number")?.Value;
                if (healthNumber.HasValue)
                {
                    if (healthNumber.Value > BoundMax && healthNumber.Value <= 10 && healthNumber.Value <= _prevMaxHealth)
                    {
                        fsm.enabled = false;
                        var go = fsm.gameObject;
                        PopLogger.Log($"Found health display for health number {healthNumber.Value} at {go}");
                        var idle = go.transform.Find("Idle").gameObject;
                        var idle_parent = idle.transform.parent.gameObject;
                        idle_parent.SetActive(false);
                        _modifiedHealthDisplays.Add(idle_parent);
                        // var sr = idle.GetComponent<tk2dSprite>();
                        // var color = sr.color;
                        // color.a = 0.5f;
                        // sr.color = color;
                        // _modifiedHealthDisplays.Add(idle);
                        // var overlay = go.transform.Find("bound_overlay").gameObject;
                        // overlay.SetActive(true);
                        // _overlays.Add(overlay);
                    }
                }
            }
            EventRegister.SendEvent(EventRegisterEvents.HealthUpdate);
            EventRegister.SendEvent(EventRegisterEvents.HeroHealed);
            EventRegister.SendEvent(EventRegisterEvents.HeroHealedToMax);
            // EventRegister.SendEvent("HUD APPEARANCE RESET");
        }

        public void RestoreUI()
        {
            foreach (var go in _overlays)
            {
                if (go is null) continue;
                go.SetActive(false);
            }
            _overlays.Clear();
            foreach (var go in _modifiedHealthDisplays)
            {
                if (go is null) continue;
                go.SetActive(true);
            }
            // foreach (var go in _modifiedHealthDisplays)
            // {
            //     if (go is null) continue;
            //     var sr = go.GetComponent<tk2dSprite>();
            //     var color = sr.color;
            //     color.a = 1f;
            //     sr.color = color;
            //     go.SetActive(false);
            // }
            // _modifiedHealthDisplays.Clear();
            EventRegister.SendEvent(EventRegisterEvents.HealthUpdate);
            EventRegister.SendEvent(EventRegisterEvents.HeroHealed);
        }

        public void ApplyBindings()
        {
            Active = true;
            _prevMaxHealth = PlayerData.instance.maxHealth;
            PlayerData.instance.maxHealth = BoundMax;
            PlayerData.instance.maxHealthBase = BoundMax;
            PlayerData.instance.health = Mathf.Min(BoundMax, PlayerData.instance.health);

            var bind_fsm = HeroController.instance.gameObject.LocateMyFSM("Bind");
            if (bind_fsm is not null)
            {
                var heal_amount = bind_fsm.FsmVariables.GetFsmInt("Heal Amount");
                _prevHealAmount = heal_amount.Value;
                heal_amount.Value = BoundHealAmount;

                bind_fsm.GetState("Set Normal").GetAction<SetIntValue>().intValue = BoundHealAmount;

                int half = (BoundHealAmount + 1) / 2;

                _prev_set_normal_value = bind_fsm.GetState("Set Normal").GetAction<SetIntValue>(0).intValue.Value;
                _prev_multi_bind_first_value = bind_fsm.GetState("Multi Bind").GetAction<SetIntValue>(0).intValue.Value;
                _prev_multi_bind_second_value = bind_fsm.GetState("Multi Bind").GetAction<SetIntValue>(1).intValue.Value;

                bind_fsm.GetState("Multi Bind").GetAction<SetIntValue>(0).intValue.Value = half;
                bind_fsm.GetState("Multi Bind").GetAction<SetIntValue>(1).intValue.Value = BoundHealAmount + 1 - half;
                PopLogger.Log($"Set bind heal amount to {BoundHealAmount} and multi bind to {half} and {BoundHealAmount + 1 - half}");
            }
            ApplyUI();
        }

        public void RestoreBindings()
        {
            if (!Active) return;
            Active = false;
            PlayerData.instance.maxHealth = _prevMaxHealth;
            PlayerData.instance.health = _prevMaxHealth;
            PlayerData.instance.maxHealthBase = _prevMaxHealth;

            var bind_fsm = HeroController.instance.gameObject.LocateMyFSM("Bind");
            if (bind_fsm is not null)
            {
                bind_fsm.FsmVariables.GetFsmInt("Heal Amount").Value = _prevHealAmount;

                bind_fsm.GetState("Set Normal").GetAction<SetIntValue>().intValue = _prev_set_normal_value;
                bind_fsm.GetState("Multi Bind").GetAction<SetIntValue>(0).intValue.Value = _prev_multi_bind_first_value;
                bind_fsm.GetState("Multi Bind").GetAction<SetIntValue>(1).intValue.Value = _prev_multi_bind_second_value;
            }
            RestoreUI();
        }
    }

    public class SilkBindings() : IBindings
    {
        public static int BoundMaxSilk => BindingsConfig.BoundMaxSilk.Value;
        public bool Active { get; private set; } = false;
        private int _prevSilk;

        void ApplyUI()
        {
            EventRegister.SendEvent(EventRegisterEvents.RegeneratedSilkChunk);
        }

        void RestoreUI()
        {
            EventRegister.SendEvent(EventRegisterEvents.RegeneratedSilkChunk);
        }

        public void ApplyBindings()
        {
            _prevSilk = PlayerData.instance.silkMax;
            PlayerData.instance.silkMax = BoundMaxSilk;
            PlayerData.instance.silk = Mathf.Min(BoundMaxSilk, PlayerData.instance.silk);
            ApplyUI();
            Active = true;
        }

        public void RestoreBindings()
        {
            if (!Active) return;
            PlayerData.instance.silkMax = _prevSilk;
            Active = false;
            RestoreUI();
        }
    }

    public class NailBindings() : IBindings
    {
        public float Multiplier => BindingsConfig.GetNailBindingMultiplier(PlayerData.instance.nailUpgrades);
        public bool Active { get; private set; } = false;

        public void ApplyBindings()
        {
            Hooks.BoundNail.Enable();
            Active = true;
        }

        public void RestoreBindings()
        {
            if (!Active) return;
            Hooks.BoundNail.Disable();
            Active = false;
        }
    }

    public class SkillBindings : IBindings
    {
        public bool Active { get; private set; } = false;

        private Dictionary<string, List<string>> _removedTools = new();

        public void ApplyBindings()
        {
            Active = true;
            _removedTools = CrestUtil.RemoveAllTools(x => x != ToolItemType.Skill);
            Hooks.PreventToolUse.Enable();
        }

        public void RestoreBindings()
        {
            if (!Active) return;
            CrestUtil.RestoreAllTools(_removedTools, x => x != ToolItemType.Skill);
            Hooks.DisablePreventToolUseSafely();
        }
    }

    public class ToolBindings : IBindings
    {
        public bool Active { get; private set; } = false;

        private Dictionary<string, List<string>> _removedTools = new();



        public void ApplyBindings()
        {
            Active = true;
            _removedTools = CrestUtil.RemoveAllTools(x => x == ToolItemType.Skill);
            Hooks.PreventToolUse.Enable();
        }

        public void RestoreBindings()
        {
            if (!Active) return;
            Active = false;
            CrestUtil.RestoreAllTools(_removedTools, x => x == ToolItemType.Skill);
            Hooks.DisablePreventToolUseSafely();
        }
    }
    public static class Bindings
    {
        public static HealthBindings HealthBindings = new();
        public static SilkBindings SilkBindings = new();
        public static NailBindings NailBindings = new();

        public static SkillBindings SkillBindings = new();

        public static ToolBindings ToolBindings = new();
        public static Transform HudCanvas => GameCameras.instance.hudCamera.transform.Find("In-game/Anchor TL/Hud Canvas Offset/Hud Canvas");

        public static void Reset()
        {
            HealthBindings.RestoreBindings();
            SilkBindings.RestoreBindings();
            NailBindings.RestoreBindings();
            ToolBindings.RestoreBindings();
            SkillBindings.RestoreBindings();

            HealthBindings = new();
            SilkBindings = new();
            NailBindings = new();
            SkillBindings = new();
            ToolBindings = new();

            Hooks.DoubleDamage?.Disable();
            Hooks.InfiniteDamage?.Disable();
            Hooks.BoundNail?.Disable();
            Hooks.PreventToolUse?.Disable();
        }
    }
}