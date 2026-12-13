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
            { "Bell Beast", BossScaling.Old },

            // Sharpened scaling
            { "Cogwork Dancers", BossScaling.Sharpened },
            { "Moss Mother 2", BossScaling.Sharpened },


            // Shining scaling
            { "Skull Tyrant", BossScaling.Shining },
            { "Sister Splinter", BossScaling.Shining },
            { "Moorwing", BossScaling.Shining },
            { "Double Conchfly", BossScaling.Shining },
            { "Last Judge", BossScaling.Shining },
            { "Garmond and Zaza", BossScaling.Shining },
            { "Trobbio", BossScaling.Shining },
            { "Chef Lugoli", BossScaling.Shining },
            { "Grandmother", BossScaling.Shining },
            { "Flower Lace", BossScaling.Shining },

            // Hivesteel scaling
            { "Savage Beastfly", BossScaling.Hivesteel },
            { "Fourth Chorus", BossScaling.Hivesteel }, // fourth chorus has insane damage debuff with palesteel needle for some reason
            { "Phantom", BossScaling.Hivesteel },
            { "Savage Beastfly 2", BossScaling.Hivesteel },
            { "Voltvyrm", BossScaling.Hivesteel },
            { "Signis & Gron", BossScaling.Hivesteel },
            { "Second Sentinel", BossScaling.Hivesteel },
            { "Shakra", BossScaling.Hivesteel },
            { "First Sinner", BossScaling.Hivesteel },

            // Bosses with None scaling (default) - all others not listed above
            // Sea of Sorrow DLC bosses are already tuned for an endgame needle, so they get
            // no HP compensation (multiplier 1f), same as BossScaling.None.
            { "Captain Blueblood", BossScaling.None },
            { "Abersham", BossScaling.None },
            { "Dreadclaw", BossScaling.None },
            { "Plasmalax", BossScaling.None },
            { "Plasmidia", BossScaling.None }
        };

        public static BossScaling GetScaling(string encounterName)
        {
            return ScalingByName.TryGetValue(encounterName, out var scaling)
                ? scaling
                : BossScaling.None;
        }
    }
}
