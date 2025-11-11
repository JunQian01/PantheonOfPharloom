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
        // Exposed hook properties. Call .Enable(), .Disable(), or check .IsEnabled
        public static ToggleableHook DoubleDamage { get; private set; }
        public static ToggleableHook InfiniteDamage { get; private set; }
        public static ToggleableHook BoundNail { get; private set; }
        public static ToggleableHook PreventToolUse { get; private set; }

        static Action<Action<PlayerData, int, bool, bool>, PlayerData, int, bool, bool> CreateDamageHook(int multiplier, bool absolute)
        {
            return (orig, self, amount, blue, mask) =>
            {
                PopLogger.Log($"calling orig with damage: {multiplier * amount}");
                orig(self, multiplier * amount, blue, !absolute && mask);
            };
        }

        // static void BindNailDamageHook(Action<HealthManager, HitInstance> orig, HealthManager self, HitInstance hit)
        // {
        //     PopLogger.Log($"Before Hit instance: {hit.AttackType}, {hit.DamageDealt}, {hit.Multiplier}, {hit.DamageScalingLevel}");
        //     if (hit.AttackType == AttackTypes.Nail || hit.AttackType == AttackTypes.NailBeam || hit.AttackType == AttackTypes.Heavy)
        //     {
        //         hit.DamageDealt = Math.Min(hit.DamageDealt, Mathf.CeilToInt(hit.DamageDealt * Bindings.NailBindings.Multiplier));
        //     }
        //     PopLogger.Log($"After Hit instance: {hit.AttackType}, {hit.DamageDealt}, {hit.Multiplier}, {hit.DamageScalingLevel}");
        //     orig(self, hit);
        // }
        static int BindNailDamageHook(PlayerData self)
        {
            var nailDamage = self.nailUpgrades switch
            {
                0 => 5,
                1 => 9,
                2 => 13,
                3 => 17,
                _ => 21,
            };

            return Mathf.CeilToInt(nailDamage * Bindings.NailBindings.Multiplier);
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
            DoubleDamage = new ToggleableHook(AccessTools.DeclaredMethod(typeof(PlayerData), nameof(PlayerData.TakeHealth)), CreateDamageHook(2, false));
            InfiniteDamage = new ToggleableHook(AccessTools.DeclaredMethod(typeof(PlayerData), nameof(PlayerData.TakeHealth)), CreateDamageHook(56, true));
            // BoundNail = new ToggleableHook(AccessTools.DeclaredMethod(typeof(HealthManager), nameof(HealthManager.TakeDamage)), BindNailDamageHook);
            BoundNail = new ToggleableHook(AccessTools.DeclaredPropertyGetter(typeof(PlayerData), nameof(PlayerData.nailDamage)), BindNailDamageHook);
            PreventToolUse = new ToggleableHook(AccessTools.DeclaredMethod(typeof(InventoryItemTool), nameof(InventoryItemTool.Submit)), InventoryToolSlotHook);
        }
        // Note: callers should now call e.g. Hooks.DoubleDamage.Enable()/Disable()
        // If you need special disable logic for PreventToolUse, use the following helper.
        public static void DisablePreventToolUseSafely()
        {
            if (Bindings.SkillBindings.Active || Bindings.ToolBindings.Active) return;
            PreventToolUse?.Disable();
        }

    }
}