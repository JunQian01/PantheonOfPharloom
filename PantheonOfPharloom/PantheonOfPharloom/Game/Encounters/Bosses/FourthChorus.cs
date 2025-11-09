using UnityEngine;

namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class FourthChorus : BossEncounter
    {
        protected override BossDeathDetectionType BossDeathDetectionType => BossDeathDetectionType.ZeroHp;
        protected override string[] BossPaths => new[] { "Boss Scene/song_golem/Song_Butt/SG_waist/Torso/SG_head" };
        
        public static EncounterDefinition Definition => new()
        {
            Name = "Fourth Chorus",
            Scene = "Bone_East_08",
            Marker = "right1",
            ComponentType = typeof(FourthChorus)
        };
        
        protected override EncounterDefinition EncounterDefinition => Definition;
    }
}
