using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    /// <summary>
    /// Plasmalax (Sea of Sorrow DLC), beneath Gamorga's laboratory.
    /// Journal record: "Blueblood Whale".
    /// Only the head has a HealthManager: "Boss Scene/Blue Whale Boss/Sorting Group/Head" (950 HP).
    /// </summary>
    public class Plasmalax : BossEncounter
    {
        protected override string[] BossPaths => ["Boss Scene/Blue Whale Boss/Sorting Group/Head"];

        public static EncounterDefinition Definition => new()
        {
            Name = "Plasmalax",
            Scene = "Bay_Island_Basement_boss",
            Marker = "",
            ComponentType = typeof(Plasmalax),
            SetupBeforeEnter = () =>
            {
                CacheUtils.CachePlayerDataBools("blueWhale_encountered");
                PlayerData.instance.SetBool("blueWhale_encountered", true);
            },
            TeardownAfterExit = () => CacheUtils.Restore()
        };

        protected override EncounterDefinition EncounterDefinition => Definition;
    }
}
