using System.Collections.Generic;
using BepInEx.Configuration;

namespace PantheonOfPharloom
{
    public static class BindingsConfig
    {
        public class NailBindingConfig
        {
            public ConfigEntry<int> DamageReduction { get; set; }
            public ConfigEntry<float> HunterCrestLevel1DamageMultiplier { get; set; }
            public ConfigEntry<float> HunterCrestLevel2DamageMultiplier { get; set; }
            public ConfigEntry<float> ShamanCrestDamageMultiplier { get; set; }
        }

        public static readonly Dictionary<int, NailBindingConfig> _nailBindingConfigs = new Dictionary<int, NailBindingConfig>();

        public static ConfigEntry<int> SharpenedNailBindingDamageReduction;
        public static ConfigEntry<int> ShiningNailBindingDamageReduction;
        public static ConfigEntry<int> HivesteelNailBindingDamageReduction;
        public static ConfigEntry<int> PalesteelNailBindingDamageReduction;

        public static ConfigEntry<float> OldNailHunterCrestLevel1DamageMultiplier;
        public static ConfigEntry<float> HunterCrestLevel2DamageMultiplier;
        public static ConfigEntry<float> HunterCrestLevel3DamageMultiplier;


        public static ConfigEntry<int> BoundMaxHealth;
        public static ConfigEntry<int> BoundHealAmount;

        public static ConfigEntry<int> BoundMaxSilk;
        public static float GetNailBindingMultiplier(int nailLevel)
        {
            return (100f - _nailBindingConfigs[nailLevel].DamageReduction.Value) / 100f;
        }

        public static float GetHunterComboMultiplier(int nailLevel, int crestLevel)
        {
            return crestLevel switch
            {
                1 => _nailBindingConfigs[nailLevel].HunterCrestLevel1DamageMultiplier.Value,
                2 => _nailBindingConfigs[nailLevel].HunterCrestLevel2DamageMultiplier.Value,
                _ => 1.0f,
            };
        }

        public static float GetShamanCrestDamageMultiplier(int nailLevel)
        {
            return _nailBindingConfigs[nailLevel].ShamanCrestDamageMultiplier.Value;
        }



        private static string SectionNameFromLevel(int nailLevel) => nailLevel switch
        {
            0 => "Nail Bindings: Old Nail",
            1 => "Nail Bindings: Sharpened Nail",
            2 => "Nail Bindings: Shining Nail",
            3 => "Nail Bindings: Hivesteel Nail",
            4 => "Nail Bindings: Palesteel Nail",
            _ => throw new KeyNotFoundException($"No nail binding config for level {nailLevel}"),
        };

        static int DefaultDamageReductionForLevel(int nailLevel) => nailLevel switch
        {
            0 => 20,
            1 => 20,
            2 => 20,
            3 => 40,
            4 => 40,
            _ => throw new KeyNotFoundException($"No default damage reduction for nail level {nailLevel}"),
        };

        static float DefaultHunterCrestDamageMultiplierForLevel(int nailLevel, int crestLevel) => (nailLevel, crestLevel) switch
        {
            (0, 1) => 1.5f,
            (0, 2) => 2f,

            (1, 1) => 1.3f,
            (1, 2) => 1.5f,

            (2, 1) => 1.2f,
            (2, 2) => 1.4f,

            (3, 1) => 1.2f,
            (3, 2) => 1.4f,

            (4, 1) => 1.15f,
            (4, 2) => 1.3f,
            _ => throw new KeyNotFoundException($"No default hunter crest damage increase for nail level {nailLevel} and crest level {crestLevel}"),
        };

        static float DefaultShamanCrestDamageMultiplierForLevel(int nailLevel) => nailLevel switch
        {
            0 => 1.2f,
            1 => 1.2f,
            2 => 1.2f,
            3 => 1.2f,
            4 => 1.2f,
            _ => throw new KeyNotFoundException($"No default shaman crest damage increase for nail level {nailLevel}"),
        };

        static void SetupNailBindingConfig(ConfigFile file, int level)
        {
            var config = new NailBindingConfig();
            _nailBindingConfigs[level] = config;
            config.DamageReduction = file.Bind(SectionNameFromLevel(level), "Damage Reduction", DefaultDamageReductionForLevel(level), new ConfigDescription($"% damage reduction when bound", new AcceptableValueRange<int>(0, 100)));
            config.HunterCrestLevel1DamageMultiplier = file.Bind(SectionNameFromLevel(level), "Hunter Crest Level 1 Damage Increase", DefaultHunterCrestDamageMultiplierForLevel(level, 1), new ConfigDescription("Damage multiplier for Hunter's Crest Level 1 when bound", new AcceptableValueRange<float>(1.0f, 2.0f), new ConfigurationManagerAttributes { ShowRangeAsPercent = true }));
            config.HunterCrestLevel2DamageMultiplier = file.Bind(SectionNameFromLevel(level), "Hunter Crest Level 2 Damage Increase", DefaultHunterCrestDamageMultiplierForLevel(level, 2), new ConfigDescription("Damage multiplier for Hunter's Crest Level 2 when bound", new AcceptableValueRange<float>(1.0f, 2.0f), new ConfigurationManagerAttributes { ShowRangeAsPercent = true }));
            config.ShamanCrestDamageMultiplier = file.Bind(SectionNameFromLevel(level), "Shaman Crest Damage Increase", DefaultShamanCrestDamageMultiplierForLevel(level), new ConfigDescription("Damage multiplier for Shaman's Crest when bound", new AcceptableValueRange<float>(1.0f, 2.0f), new ConfigurationManagerAttributes { ShowRangeAsPercent = true }));
        }

        public static void Initialize(ConfigFile file)
        {
            for (int level = 0; level <= 4; level++)
            {
                SetupNailBindingConfig(file, level);
            }


            BoundMaxHealth = file.Bind("Bindings: Health", "Bound Max Health", 5, new ConfigDescription("Maximum health while bound", new AcceptableValueRange<int>(1, 10)));
            BoundHealAmount = file.Bind("Bindings: Health", "Bound Heal Amount", 2, new ConfigDescription("Amount healed while bound", new AcceptableValueRange<int>(0, 3)));
            BoundMaxSilk = file.Bind("Bindings: Silk", "Bound Max Silk", 9, new ConfigDescription("Maximum silk while bound", new AcceptableValueRange<int>(1, 18)));
        }
    }
}