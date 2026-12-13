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

        public static EncounterDefinition Definition => new()
        {
            Name = "Abersham",
            Scene = "Bay_Island_Pillars",
            Marker = "door_arriveByBoat",
            ComponentType = typeof(Abersham),
            SetupBeforeEnter = () =>
            {
                CacheUtils.CachePlayerDataBools(
                    "defeatedBayGull",
                    "bayHugeGullAttackingTavern",
                    "bayHugeGullChasedFromTavern"
                );
                PlayerData.instance.SetBool("defeatedBayGull", false);
                PlayerData.instance.SetBool("bayHugeGullAttackingTavern", false);
                PlayerData.instance.SetBool("bayHugeGullChasedFromTavern", true);
            },
            TeardownAfterExit = () => CacheUtils.Restore()
        };

        protected override EncounterDefinition EncounterDefinition => Definition;
    }
}
