using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    /// <summary>
    /// Plasmalax (Sea of Sorrow DLC), beneath Gamorga's laboratory.
    /// Journal record: "Blueblood Whale".
    /// Only the head has a HealthManager: "Boss Scene/Blue Whale Boss/Sorting Group/Head" (950 HP).
    ///
    /// "Bay_Island_Basement_boss" is an additive overlay scene (only 2 roots, no
    /// _SceneManager). The real room is "Bay_Island_Basement", whose "Boss Scene Loader"
    /// attaches the overlay when BaySubmersibleDidFirstTravel is false.
    /// </summary>
    public class Plasmalax : BossEncounter
    {
        protected override string[] BossPaths => ["Boss Scene/Blue Whale Boss/Sorting Group/Head"];

        public static EncounterDefinition Definition => new()
        {
            Name = "Plasmalax",
            Scene = "Bay_Island_Basement",
            Marker = "left2",
            // The arena floor is the hard water surface at y ~= 5.4 (Surface Water Region).
            CustomSpawnPoint = new Vector2(295f, 7f),
            ComponentType = typeof(Plasmalax),
            SetupBeforeEnter = () =>
            {
                CacheUtils.CachePlayerDataBools("blueWhale_encountered", "BaySubmersibleDidFirstTravel");
                PlayerData.instance.SetBool("blueWhale_encountered", true);
                // "Boss Scene Loader" test in Bay_Island_Basement.
                PlayerData.instance.SetBool("BaySubmersibleDidFirstTravel", false);
            },
            TeardownAfterExit = () => CacheUtils.Restore()
        };

        protected override EncounterDefinition EncounterDefinition => Definition;
    }
}
