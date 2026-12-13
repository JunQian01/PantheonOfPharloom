using System;
using BepInEx.Configuration;
using TeamCherry.Localization;

namespace PantheonOfPharloom
{
    public enum ModLanguage
    {
        Auto,
        English,
        ChineseSimplified
    }

    /// <summary>
    /// Localization helper for the mod's own UI strings.
    /// Boss names/descriptions come from the game's journal and are already localized by the game itself,
    /// so only strings created by this mod are handled here.
    /// </summary>
    public static class Loc
    {
        public static ConfigEntry<ModLanguage> Setting { get; set; }

        private static bool? _isChinese;

        public static bool IsChinese => _isChinese ??= ResolveIsChinese();

        private static bool ResolveIsChinese()
        {
            switch (Setting?.Value ?? ModLanguage.Auto)
            {
                case ModLanguage.English:
                    return false;
                case ModLanguage.ChineseSimplified:
                    return true;
                default:
                    return DetectGameLanguage();
            }
        }

        private static bool DetectGameLanguage()
        {
            try
            {
                var code = Language.CurrentLanguage();
                return code is LanguageCode.ZH or LanguageCode.ZH_CN or LanguageCode.ZH_TW or LanguageCode.ZH_HK or LanguageCode.ZH_SG;
            }
            catch (Exception e)
            {
                PopLogger.LogError($"Failed to detect game language, falling back to English: {e.Message}");
                return false;
            }
        }

        public static void Invalidate() => _isChinese = null;

        /// <summary>Returns the Simplified Chinese string when the mod is running in Chinese, otherwise the English one.</summary>
        public static string T(string en, string zh) => IsChinese ? zh : en;
    }
}
