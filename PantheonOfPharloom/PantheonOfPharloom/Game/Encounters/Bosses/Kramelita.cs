using System.Collections;
using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class Kramelita : BossEncounter
    {
        public static EncounterDefinition Definition => new()
        {
            Name = "Kramelita",
            Scene = "Memory_Ant_Queen",
            Marker = "door_wakeInMemory",
            ComponentType = typeof(Kramelita),
            SetupBeforeEnter = () =>
            {
                PlayerData.instance.defeatedAntQueen = false;
            },
            TeardownAfterExit = () =>
            {
                PlayerData.instance.defeatedAntQueen = true;
            }
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;

        public override void OnPlayerEnter()
        {
            base.OnPlayerEnter();
            if (PantheonOfPharloom.Instance.IgnoreGauntlets.Value)
            {
                var battle_scene = GameObject.Find("Boss Scene/Battle Scene")?.gameObject?.GetComponent<BattleScene>();

                if (battle_scene is null) return;
                IEnumerator WaitForChallenge()
                {
                    yield return new WaitUntil(() => battle_scene.started);
                    battle_scene.BattleCompleted();
                    battle_scene.DoEndBattle();
                }
                GameManager.instance.StartCoroutine(WaitForChallenge());
            }
        }
    }
}
