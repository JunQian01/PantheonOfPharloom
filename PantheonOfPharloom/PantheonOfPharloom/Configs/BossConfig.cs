using BepInEx.Configuration;

namespace PantheonOfPharloom
{
    public static class BossConfig
    {
        public static ConfigEntry<bool> IgnoreGauntlets;
        public static void Initialize(ConfigFile file)
        {
            IgnoreGauntlets = file.Bind("Settings", "Disable gauntlets", false, "Disable fight guantlets");

        }
    }
}