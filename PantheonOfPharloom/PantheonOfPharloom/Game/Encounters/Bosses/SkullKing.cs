namespace PantheonOfPharloom.Game.Encounters.Bosses
{
    public class SkullKing : BossEncounter
    {
        protected override BossScaling BossScaling => BossScaling.Shining;
        protected override string[] BossPaths => ["Boss Scene/Skull King"];
        public static EncounterDefinition Definition => new()
        {
            Name = "Skull Tyrant",
            Scene = "Bone_15",
            Marker = "left1",
            ComponentType = typeof(SkullKing),
        };

        protected override EncounterDefinition EncounterDefinition => Definition;
    }
}