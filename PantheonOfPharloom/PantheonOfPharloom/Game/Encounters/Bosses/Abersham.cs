using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    /// <summary>
    /// Abersham the Insatiable (Sea of Sorrow DLC).
    /// Journal record: "Gull Boss". Boss object: "Boss Scene/Bay Gull Huge" (1000 HP).
    /// </summary>
    public class Abersham : BossEncounter
    {
        protected override string[] BossPaths => ["Boss Scene/Bay Gull Huge"];

        // Restored through its own handle: the controller sets up the next encounter before it
        // tears down the previous one, which would otherwise pop the wrong snapshot.
        private static CacheUtils.BoolCache _flag_cache;

        public static EncounterDefinition Definition => new()
        {
            Name = "Abersham",
            Scene = "Bay_Island_Pillars",
            Marker = "door_arriveByBoat",
            ComponentType = typeof(Abersham),
            SetupBeforeEnter = () =>
            {
                _flag_cache = CacheUtils.CacheOwnedPlayerDataBools(
                    "defeatedBayGull",
                    "bayHugeGullAttackingTavern",
                    "bayHugeGullChasedFromTavern"
                );
                PlayerData.instance.SetBool("defeatedBayGull", false);
                PlayerData.instance.SetBool("bayHugeGullAttackingTavern", false);
                PlayerData.instance.SetBool("bayHugeGullChasedFromTavern", true);
            },
            TeardownAfterExit = () =>
            {
                _flag_cache?.Restore();
                _flag_cache = null;
            }
        };

        protected override EncounterDefinition EncounterDefinition => Definition;
    }
}
