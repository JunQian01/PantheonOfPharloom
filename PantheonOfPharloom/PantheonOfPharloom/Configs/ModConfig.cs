using BepInEx.Configuration;

namespace PantheonOfPharloom
{
    public static class ModConfig
    {
        public static ConfigEntry<bool> SaveGame;
        public static ConfigEntry<ModLanguage> Language;

        public static void Initialize(ConfigFile file)
        {
            SaveGame = file.Bind("Settings", "Enable save game", false, "Enable saving game while mod is active");
            Language = file.Bind("Settings", "UI language", ModLanguage.Auto,
                "Language used by the mod's own UI. Auto follows the game language (Chinese when the game is in Chinese).");
            Loc.Setting = Language;
        }
    }
}