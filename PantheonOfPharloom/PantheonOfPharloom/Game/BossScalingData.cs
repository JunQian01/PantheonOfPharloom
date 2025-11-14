using System.Collections.Generic;

namespace PantheonOfPharloom.Game
{
    public static class BossScalingData
    {
        public static readonly Dictionary<string, BossScaling> ScalingByName = new()
        {
            // Old scaling
            { "Moss Mother", BossScaling.Old },
            { "Fire Lace", BossScaling.Old },
            { "Widow", BossScaling.Old },

            // Sharpened scaling
            { "Bell Beast", BossScaling.Sharpened },
            { "Cogwork Dancers", BossScaling.Sharpened },
            { "Moss Mother 2", BossScaling.Sharpened },
            { "Sister Splinter", BossScaling.Sharpened },
            { "Moorwing", BossScaling.Sharpened },

            // Hivesteel scaling
            { "Savage Beastfly", BossScaling.Hivesteel },
            { "Savage Beastfly 2", BossScaling.Hivesteel },
            { "Voltvyrm", BossScaling.Hivesteel },
            { "Signis & Gron", BossScaling.Hivesteel },

            // Shining scaling
            { "Skull Tyrant", BossScaling.Shining },
            { "Double Conchfly", BossScaling.Shining },
            { "Phantom", BossScaling.Shining },
            { "Last Judge", BossScaling.Shining },
            { "Garmond and Zaza", BossScaling.Shining },
            { "Trobbio", BossScaling.Shining },
            { "Chef Lugoli", BossScaling.Shining },
            { "Grandmother", BossScaling.Shining },
            { "First Sinner", BossScaling.Shining },
            { "Second Sentinel", BossScaling.Shining },
            { "Shakra", BossScaling.Shining },
            { "Flower Lace", BossScaling.Shining },

            // Bosses with None scaling (default) - all others not listed above
        };

        public static BossScaling GetScaling(string encounterName)
        {
            return ScalingByName.TryGetValue(encounterName, out var scaling)
                ? scaling
                : BossScaling.None;
        }
    }
}
