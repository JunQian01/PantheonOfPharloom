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
                BossUtil.SkipBossGauntlet(GameObject.Find("Boss Scene/Battle Scene")?.gameObject?.GetComponent<BattleScene>(), true);
            }
        }
    }
}
