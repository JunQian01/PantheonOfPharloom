using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PantheonOfPharloom.Game
{
    public static class BossUtil
    {
        static IEnumerable<HealthManager> FindBossesAutomatic()
        {
            var manual_hm = GameObject.FindObjectsByType<HealthManager>(FindObjectsSortMode.None).OrderByDescending(x => x.hp).GroupBy(x => x.hp).FirstOrDefault();
            if (manual_hm == null)
            {
                PopLogger.LogError("Could not automatically find boss, set the boss path.");
                return [];
            }
            PopLogger.Log($"Found boss automatically: {string.Join(",", manual_hm.Select(x => x.name))}");
            return manual_hm;
        }
        public static IEnumerable<HealthManager> FindBossesFromPaths(string[] boss_paths)
        {
            if (boss_paths.Length == 0)
            {
                PopLogger.Log("Boss paths were empty, trying to find automatically...");
                return FindBossesAutomatic();
            }
            return boss_paths.GetComponenFromPaths<HealthManager>();
        }

        static float GetNailDamage(BossScaling type)
        {
            return type switch
            {
                BossScaling.Old => 5f,
                BossScaling.Sharpened => 9f,
                BossScaling.Shining => 13f,
                BossScaling.Hivesteel => 17f,
                BossScaling.Palesteel => 21f,
                _ => throw new NotImplementedException()
            };
        }

        public static float GetMultiplier(BossScaling type)
        {
            if (type == BossScaling.None)
                return 1f;
            var ratio = GetNailDamage(BossScaling.Palesteel) / GetNailDamage(type);
            return Mathf.Max(1f, ratio);
        }
        public static void ScaleBossHP(HealthManager hm, float mul)
        {
            hm.hp = Mathf.CeilToInt(mul * hm.hp);
            hm.initHp = hm.hp;
            hm.AddHP(hm.hp, hm.hp);
            PopLogger.Log($"Scaled health for {hm.gameObject} to {hm.hp}");
        }

        public static void ScaleTransitionHP(string boss_path, string fsm_name, float mul, params string[] variables)
        {
            var boss = GameObject.Find(boss_path) ?? GameObjectUtil.FindGameObjectFromScene(boss_path);
            if (boss is null)
            {
                PopLogger.Log("Could not find boss to scale HP");
                return;
            }

            var fsm = boss.LocateMyFSM(fsm_name);

            if (fsm is null)
            {
                PopLogger.Log("could not find fsm for scaling");
                return;
            }

            foreach (var var_name in variables)
            {
                var fsm_int = fsm.FsmVariables.GetFsmInt(var_name);
                if (fsm_int is null)
                {
                    PopLogger.Log($"Could not find fsm int: {var_name}");
                    continue;
                }
                fsm_int.Value = Mathf.CeilToInt(fsm_int.Value * mul);
                PopLogger.Log($"Setting {var_name} to {fsm_int.Value}");
            }

            PopLogger.Log($"Patched transition hps for {boss}");
        }

        public static void SkipBossGauntlet(BattleScene battle_scene, bool do_end = false)
        {
            if (battle_scene is null) return;
            battle_scene.waves = [battle_scene.waves.Last()];
            IEnumerator WaitForChallenge()
            {
                yield return new WaitUntil(() => battle_scene.started);
                if (do_end)
                {
                    battle_scene.BattleCompleted();
                    battle_scene.DoEndBattle();
                }
            }
            GameManager.instance.StartCoroutine(WaitForChallenge());
        }
    }
}