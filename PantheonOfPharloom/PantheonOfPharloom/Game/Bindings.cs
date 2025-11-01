using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace PantheonOfPharloom
{
    public interface IBindings
    {
        void ApplyBindings();
        void RestoreBindings();
    }

    public class HealthBindings(int boundMax) : IBindings
    {
        private List<GameObject> _overlays = [];

        private List<GameObject> _modifiedHealthDisplays = [];
        private int _prevMaxHealth;

        private void ApplyUI()
        {
            EventRegister.SendEvent(EventRegisterEvents.HealthUpdate);
            EventRegister.SendEvent(EventRegisterEvents.HeroHealed);
            EventRegister.SendEvent(EventRegisterEvents.HeroHealedToMax);
            
            // do this later....
            IEnumerator WaitAndExecute()
            {
                _overlays.Clear();
                var hud = GameCameras.instance.hudCamera.transform.Find("In-game/Anchor TL/Hud Canvas Offset/Hud Canvas");
                var health = hud.Find("Health").gameObject;

                PopLogger.Log($"Found health {health}");
                foreach (var fsm in Enumerable.Range(0, health.transform.childCount).Select(i => health.transform.GetChild(i).gameObject.LocateMyFSM("health_display")))
                {
                    if (fsm is null) continue;

                    var healthNumber = fsm.FsmVariables.GetFsmInt("Health Number")?.Value;
                    if (healthNumber.HasValue)
                    {
                        if (healthNumber.Value > boundMax && healthNumber.Value <= 10 && healthNumber.Value <= _prevMaxHealth)
                        {
                            yield return null;
                            var go = fsm.gameObject;
                            PopLogger.Log($"Found health display for health number {healthNumber.Value} at {go}");
                            var idle = go.transform.Find("Idle").gameObject;
                            idle.SetActive(true);
                            // var sr = idle.GetComponent<tk2dSprite>();
                            // var color = sr.color;
                            // color.a = 0.5f;
                            // sr.color = color;
                            // _modifiedHealthDisplays.Add(idle);
                            var overlay = go.transform.Find("bound_overlay").gameObject;
                            overlay.SetActive(true);
                            _overlays.Add(overlay);
                        }
                    }
                }
            }

            GameManager.instance.StartCoroutine(WaitAndExecute());
            // EventRegister.SendEvent("HUD APPEARANCE RESET");
        }

        private void RestoreUI()
        {
            foreach (var go in _overlays)
            {
                if (go is null) continue;
                go.SetActive(false);
            }
            _overlays.Clear();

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
            _prevMaxHealth = PlayerData.instance.maxHealth;
            PlayerData.instance.maxHealth = boundMax;
            PlayerData.instance.health = Mathf.Min(boundMax, PlayerData.instance.health);
            ApplyUI();
        }

        public void RestoreBindings()
        {
            PlayerData.instance.maxHealth = _prevMaxHealth;
            RestoreUI();
        }
    }
    public static class Bindings
    {
        public static readonly HealthBindings HealthBindings = new(4);
    }
}