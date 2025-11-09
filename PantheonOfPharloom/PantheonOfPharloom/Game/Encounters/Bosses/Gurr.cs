using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class Gurr : BossEncounter
    {
        public static EncounterDefinition Definition => new()
        {
            Name = "Gurr",
            Scene = "Bone_East_18b",
            Marker = "top1",
            ComponentType = typeof(Gurr),
            SetupBeforeEnter = () =>
            {
                PlayerData.instance.encounteredAntTrapper = true;
            }
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;
    }
}
