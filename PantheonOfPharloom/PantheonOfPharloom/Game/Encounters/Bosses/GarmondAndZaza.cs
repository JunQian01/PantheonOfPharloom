using System.Collections;
using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class GarmondAndZaza : BossEncounter
    {
        protected override BossScaling BossScaling => BossScaling.Shining;
        protected override BossDeathDetectionType BossDeathDetectionType => BossDeathDetectionType.ZeroHp;
        
        public static EncounterDefinition Definition => new()
        {
            Name = "Garmond and Zaza",
            Scene = "Library_09",
            Marker = "left1",
            TransitionDelay = 2.0f,
            ComponentType = typeof(GarmondAndZaza),
            SetupBeforeEnter = () =>
            {
                GameManager.instance.playerData.garmondInLibrary = true;
            }
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;

        public override void OnPlayerEnter()
        {
            base.OnPlayerEnter();
            IEnumerator Wait()
            {
                var go = GameObjectUtil.FindGameObjectFromScene("Black Thread States/Normal World/Scene Control/Garmond Scene/Garmond Fighter/Citadel Library NPC");
                if (go is null)
                {
                    PopLogger.Log("garmond go was null");
                    yield break;
                }
                yield return new WaitUntil(() => go.activeSelf);
                go.LocateMyFSM("Dialogue").SetState("Battle Start");
                PopLogger.Log("set fsm to start battle");
            }
            GameManager.instance.StartCoroutine(Wait());
        }
    }
}
