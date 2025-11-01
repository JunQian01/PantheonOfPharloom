using System;
using System.Collections.Generic;
using HarmonyLib;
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
            BoundNail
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
        public static void Initialize()
        {
            _hooks[HookBehavior.DoubleDamage] = new ToggleableHook(AccessTools.DeclaredMethod(typeof(PlayerData), nameof(PlayerData.TakeHealth)), CreateDamageHook(2, false));
            _hooks[HookBehavior.InfiniteDamage] = new ToggleableHook(AccessTools.DeclaredMethod(typeof(PlayerData), nameof(PlayerData.TakeHealth)), CreateDamageHook(56, true));
            _hooks[HookBehavior.BoundNail] = new ToggleableHook(AccessTools.DeclaredMethod(typeof(HealthManager), nameof(HealthManager.TakeDamage)), BindNailDamageHook);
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
    }
}