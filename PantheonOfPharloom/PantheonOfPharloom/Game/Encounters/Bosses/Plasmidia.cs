using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    /// <summary>
    /// Plasmidia (Sea of Sorrow DLC), optional boss of the Drowned Depths.
    /// Journal record: "Blueblood Angel". Boss object: "Boss Scene/Blue Angel" (1750 HP).
    /// </summary>
    public class Plasmidia : BossEncounter
    {
        protected override string[] BossPaths => ["Boss Scene/Blue Angel"];

        public static EncounterDefinition Definition => new()
        {
            Name = "Plasmidia",
            Scene = "Bay_Cave_10",
            Marker = "left1",
            ComponentType = typeof(Plasmidia),
            SetupBeforeEnter = () =>
            {
                CacheUtils.CachePlayerDataBools(
                    "defeatedBlueAngel",
                    "encounteredBlueAngel"
                );
                PlayerData.instance.SetBool("defeatedBlueAngel", false);
                PlayerData.instance.SetBool("encounteredBlueAngel", true);
            },
            TeardownAfterExit = () => CacheUtils.Restore()
        };

        protected override EncounterDefinition EncounterDefinition => Definition;
    }
}
