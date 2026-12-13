using UnityEngine;

namespace PantheonOfPharloom
{
    public static class Colors
    {
        public static readonly Color Disable = new(0.5f, 0.5f, 0.5f, 0.75f);
        public static readonly Color Pharloom = new(0.42f, 0.80f, 0.37f); // #6BCB5F
        public static readonly Color Citadel = new(0.91f, 0.71f, 0.28f); // #E8B647
        public static readonly Color Abyss = new(0.48f, 0.30f, 1.00f); // #7A4DFF
        public static readonly Color Sea = new(0.30f, 0.72f, 0.86f); // #4DB8DB - Sea of Sorrow
        public static readonly Color Final = new(1.00f, 0.94f, 0.66f); // #FFEFA8

        public static readonly Color Bronze = Citadel;
        public static readonly Color Silver = new(0.74f, 0.73f, 0.73f);
        public static readonly Color Gold = Final;
    }
}