using BepInEx.Configuration;

namespace PantheonOfPharloom
{
    public static class BindingsConfig
    {
        public static ConfigEntry<int> OldNailBindingDamageReduction;
        public static ConfigEntry<int> SharpenedNailBindingDamageReduction;
        public static ConfigEntry<int> ShiningNailBindingDamageReduction;
        public static ConfigEntry<int> HivesteelNailBindingDamageReduction;
        public static ConfigEntry<int> PalesteelNailBindingDamageReduction;

        public static ConfigEntry<int> BoundMaxHealth;

        public static ConfigEntry<int> BoundMaxSilk;
        public static float GetNailBindingMultiplier(int nailLevel)
        {
            return nailLevel switch
            {
                0 => (100 - OldNailBindingDamageReduction.Value) / 100f,
                1 => (100 - SharpenedNailBindingDamageReduction.Value) / 100f,
                2 => (100 - ShiningNailBindingDamageReduction.Value) / 100f,
                3 => (100 - HivesteelNailBindingDamageReduction.Value) / 100f,
                4 => (100 - PalesteelNailBindingDamageReduction.Value) / 100f,
                _ => 0,
            };
        }

        public const string NAIL_BINDING_SECTION = "Nail Bindings Damage Reduction";

        public const string HEALTH_BINDING_SECTION = "Health Bindings";
        public static void Initialize(ConfigFile file)
        {
            OldNailBindingDamageReduction = file.Bind(NAIL_BINDING_SECTION, "Old Nail", 20, new ConfigDescription("% damage reduction for old nail when bound", new AcceptableValueRange<int>(0, 100)));
            SharpenedNailBindingDamageReduction = file.Bind(NAIL_BINDING_SECTION, "Sharpened Nail", 20, new ConfigDescription("% damage reduction for sharpened nail when bound", new AcceptableValueRange<int>(0, 100)));
            ShiningNailBindingDamageReduction = file.Bind(NAIL_BINDING_SECTION, "Shining Nail", 20, new ConfigDescription("% damage reduction for shining nail when bound", new AcceptableValueRange<int>(0, 100)));
            HivesteelNailBindingDamageReduction = file.Bind(NAIL_BINDING_SECTION, "Hivesteel Nail", 20, new ConfigDescription("% damage reduction for hivesteel nail when bound", new AcceptableValueRange<int>(0, 100)));
            PalesteelNailBindingDamageReduction = file.Bind(NAIL_BINDING_SECTION, "Palesteel Nail", 80, new ConfigDescription("% damage reduction for palesteel nail when bound", new AcceptableValueRange<int>(0, 100)));

            BoundMaxHealth = file.Bind(HEALTH_BINDING_SECTION, "Bound Max Health", 5, new ConfigDescription("Maximum health while bound", new AcceptableValueRange<int>(1, 10)));
            BoundMaxHealth.SettingChanged += (s, e) =>
            {
                Bindings.HealthBindings?.RestoreBindings();
                Bindings.HealthBindings = new(BoundMaxHealth.Value);
            };

            BoundMaxSilk = file.Bind("Silk Bindings", "Bound Max Silk", 9, new ConfigDescription("Maximum silk while bound", new AcceptableValueRange<int>(1, 18)));
            BoundMaxSilk.SettingChanged += (s, e) =>
            {
                Bindings.SilkBindings?.RestoreBindings();
                Bindings.SilkBindings = new(BoundMaxSilk.Value);
            };
        }
    }
}