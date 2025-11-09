using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class TormentedTrobbio : BossEncounter
    {
        protected override string[] BossPaths => new[] { "Grand Stage Scene/Boss Scene TormentedTrobbio/Tormented Trobbio" };
        
        public static EncounterDefinition Definition => new()
        {
            Name = "Tormented Trobbio",
            Scene = "Library_13",
            Marker = "left1",
            CustomSpawnPoint = new Vector2(64f, 15f),
            ComponentType = typeof(TormentedTrobbio),
            SetupBeforeEnter = () =>
            {
                PlayerData.instance.blackThreadWorld = true;
                PlayerData.instance.encounteredTormentedTrobbio = true;
            }
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;

        public override void OnPlayerEnter()
        {
            base.OnPlayerEnter();
            GameObjectUtil.FindGameObjectFromScene("Grand Stage Scene/Boss Scene TormentedTrobbio")?.SetActive(true);
        }
    }
}
