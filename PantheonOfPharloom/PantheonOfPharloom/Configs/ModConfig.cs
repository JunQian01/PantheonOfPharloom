using BepInEx.Configuration;

namespace PantheonOfPharloom
{
    public static class ModConfig
    {
        public static ConfigEntry<bool> SaveGame;

        public static void Initialize(ConfigFile file)
        {
            SaveGame = file.Bind("Settings", "Enable save game", false, "Enable saving game while mod is active");
        }
    }
}