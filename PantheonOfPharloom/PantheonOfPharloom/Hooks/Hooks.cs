using System;
using System.Collections.Generic;
using HarmonyLib;
using HutongGames.PlayMaker.Actions;
using MonoMod.RuntimeDetour;
using UnityEngine;

namespace PantheonOfPharloom
{

    public class Hooks
    {
        public enum HookBehavior
        {
            DoubleDamage,
            InfiniteDamage,
            BoundNail,

            PreventToolUse
        }

        private static readonly Dictionary<HookBehavior, ToggleableHook> _hooks = new Dictionary<HookBehavior, ToggleableHook>();

        static Action<Action<PlayerData, int, bool, bool>, PlayerData, int, bool, bool> CreateDamageHook(int multiplier, bool absolute)
        {
            return (orig, self, amount, blue, mask) =>
            {
                PopLogger.Log($"calling orig with damage: {multiplier * amount}");
                orig(self, multiplier * amount, blue, !absolute && mask);
            };
        }

        static void BindNailDamageHook(Action<HealthManager, HitInstance> orig, HealthManager self, HitInstance hit)
        {
            if (hit.AttackType == AttackTypes.Nail || hit.AttackType == AttackTypes.NailBeam || hit.AttackType == AttackTypes.Heavy)
            {
                hit.DamageDealt = Math.Min(hit.DamageDealt, Mathf.CeilToInt(PlayerData.instance.nailDamage * Bindings.NailBindings.Multiplier));
            }
            orig(self, hit);
        }

        static bool InventoryToolSlotHook(Func<InventoryItemTool, bool> orig, InventoryItemTool self)
        {
            if (self.ToolType == ToolItemType.Skill)
            {
                if (Bindings.SkillBindings.Active)
                {
                    PopLogger.Log($"Preventing tool use for {self.name}");
                    return false;
                }
            }
            else
            {
                if (Bindings.ToolBindings.Active)
                {
                    PopLogger.Log($"Preventing tool use for {self.name}");
                    return false;
                }
            }
            return orig(self);
        }
        public static void Initialize()
        {
            _hooks[HookBehavior.DoubleDamage] = new ToggleableHook(AccessTools.DeclaredMethod(typeof(PlayerData), nameof(PlayerData.TakeHealth)), CreateDamageHook(2, false));
            _hooks[HookBehavior.InfiniteDamage] = new ToggleableHook(AccessTools.DeclaredMethod(typeof(PlayerData), nameof(PlayerData.TakeHealth)), CreateDamageHook(56, true));
            _hooks[HookBehavior.BoundNail] = new ToggleableHook(AccessTools.DeclaredMethod(typeof(HealthManager), nameof(HealthManager.TakeDamage)), BindNailDamageHook);
            _hooks[HookBehavior.PreventToolUse] = new ToggleableHook(AccessTools.DeclaredMethod(typeof(InventoryItemTool), nameof(InventoryItemTool.Submit)), InventoryToolSlotHook);
        }

        public static void EnableDoubleDamage()
        {
            PopLogger.Log($"enabling double damage");
            _hooks[HookBehavior.DoubleDamage].Enable();
        }
        public static void DisableDoubleDamage()
        {
            PopLogger.Log($"disabling double damage");
            _hooks[HookBehavior.DoubleDamage].Disable();
        }
        public static void EnableInfiniteDamage()
        {
            _hooks[HookBehavior.InfiniteDamage].Enable();
        }
        public static void DisableInfiniteDamage()
        {
            _hooks[HookBehavior.InfiniteDamage].Disable();
        }

        public static void EnableBoundNail()
        {
            _hooks[HookBehavior.BoundNail].Enable();
        }

        public static void DisableBoundNail()
        {
            _hooks[HookBehavior.BoundNail].Disable();
        }
        public static void EnablePreventToolUse()
        {
            _hooks[HookBehavior.PreventToolUse].Enable();
        }

        public static void DisablePreventToolUse()
        {
            if (Bindings.SkillBindings.Active || Bindings.ToolBindings.Active) return;
            _hooks[HookBehavior.PreventToolUse].Disable();
        }
    }
}