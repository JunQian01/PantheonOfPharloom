using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Configuration;
using HutongGames.PlayMaker.Actions;
using PantheonOfPharloom.Game;
using UnityEngine;

namespace PantheonOfPharloom
{
    /// <summary>
    /// Base class for encounter entries (serialization-friendly)
    /// </summary>
    public class EncounterItem
    {
        public string Name;

        public override string ToString()
        {
            return Name;
        }
    }

    /// <summary>
    /// Represents a boss entry with health scaling value
    /// </summary>
    public class BossItem : EncounterItem
    {
        public float Scaling = 0.5f;
    }

    public static class BossConfig
    {
        private static readonly Dictionary<ConfigDefinition, VerticalReorderableList<EncounterItem>> _drawers = new();
        private static readonly ScalingSliderConfig _sliderConfig = new(0.1f, 5f, 0.5f);

        public static Dictionary<string, BossItem> BossItemCache = new();

        public static ConfigEntry<bool> IgnoreGauntlets;
        public static ConfigEntry<List<BossItem>> BossInfos;
        public static ConfigEntry<List<EncounterItem>> P1Bosses;

        public static ConfigEntry<List<EncounterItem>> P2Bosses;

        public static ConfigEntry<List<EncounterItem>> P3Bosses;

        public static ConfigEntry<List<EncounterItem>> P4Bosses;

        public static List<string> AllEncounterNames => [.. P1Bosses.Value.Select(x => x.Name), "Bench", .. P2Bosses.Value.Select(x => x.Name), "Bench", .. P3Bosses.Value.Select(x => x.Name), "Bench", .. P4Bosses.Value.Select(x => x.Name)];

        static IEnumerable<EncounterItem> CreateDefaultConfigFromEncounters(IEnumerable<EncounterDefinition> bosses)
        {
            foreach (var encounter in bosses)
            {
                // this is ok for now
                if (encounter.Name == "Bench")
                {
                    yield return new EncounterItem
                    {
                        Name = encounter.Name
                    };
                }
                else
                {
                    yield return new BossItem
                    {
                        Name = encounter.Name,
                        Scaling = BossUtil.GetMultiplier(BossScalingData.GetScaling(encounter.Name))
                    };
                };
            }
        }

        private static ConfigEntry<List<BossItem>> CreateBossInfoEntry(ConfigFile file, string section, string key, string description, int order, List<BossItem> defaultValue)
        {
            return file.Bind(section, key, defaultValue.Select(e => new BossItem { Name = e.Name, Scaling = e.Scaling }).ToList(),
                new ConfigDescription(description, null, new ConfigurationManagerAttributes
                {
                    CustomDrawer = (entry) =>
                    {
                        if (!_drawers.TryGetValue(entry.Definition, out var list))
                        {
                            var bossList = entry.BoxedValue as List<BossItem>;

                            // Cache BossItems for quick lookup
                            foreach (var boss in bossList)
                            {
                                BossItemCache[boss.Name] = boss;
                            }
                            // Cast to List<EncounterItem> for the reorderable list
                            var encounterList = bossList.Cast<EncounterItem>().ToList();
                            list = new VerticalReorderableList<EncounterItem>(encounterList, () => new BossItem { Name = "New Boss" })
                            {
                                AllowReordering = false,
                                ShowAddButton = false,
                                ShowRemoveButtons = false
                            };

                            // Create and cache the drawer instance for boss items with scaling
                            var drawer = new BossItemDrawer(list, new ScalingSliderConfig(0.1f, 5f));

                            list.DrawElement = (index, rect, item) => drawer.DrawElement(index, rect, item);

                            // Add reset button in footer
                            list.DrawFooter = () =>
                            {
                                if (GUILayout.Button("Reset to Defaults", GUILayout.Height(30f)))
                                {
                                    // TODO: fix this properly
                                    list.Items.Clear();
                                    list.Items.AddRange(defaultValue.Select(e => new BossItem { Name = e.Name, Scaling = e.Scaling }));
                                    if (_drawers.Remove(entry.Definition))
                                    {
                                        entry.BoxedValue = defaultValue.Select(e => new BossItem { Name = e.Name, Scaling = e.Scaling }).ToList();
                                        PopLogger.Log("Reset BossInfos to default values");
                                    }
                                }
                                if (GUILayout.Button("Save", GUILayout.Height(30f)))
                                {
                                    (entry as ConfigEntry<List<BossItem>>).Value = entry.BoxedValue as List<BossItem>;
                                }
                            };

                            _drawers[entry.Definition] = list;
                        }

                        list.Draw();
                        entry.BoxedValue = list.Items.Cast<BossItem>().ToList();

                    },
                    Order = order,
                    HideSettingName = true
                })
            );
        }

        private static ConfigEntry<List<EncounterItem>> CreateEncounterListEntry(ConfigFile file, string section, string key, string description, int order, List<EncounterItem> defaultValue)
        {
            return file.Bind(section, key, defaultValue.Select(e => new EncounterItem { Name = e.Name }).ToList(),
                new ConfigDescription(description, null, new ConfigurationManagerAttributes
                {
                    CustomDrawer = (entry) =>
                    {
                        if (!_drawers.TryGetValue(entry.Definition, out var list))
                        {
                            var encounterList = entry.BoxedValue as List<EncounterItem>;
                            list = new VerticalReorderableList<EncounterItem>(encounterList, () => new EncounterItem { Name = "New Encounter" })
                            {
                                AllowReordering = true,
                                ShowAddButton = true,
                                ShowRemoveButtons = true,
                            };

                            // Create simple drawer for encounter items (no scaling)
                            var drawer = new EncounterItemDrawer(list);

                            list.DrawElement = (index, rect, item) => drawer.DrawElement(index, rect, item);

                            // Create filterable dropdown with all bosses from BossLists
                            var dropdown = new FilterableDropdown(BossLists.AllBossNames.ToList(), (selectedName) =>
                            {
                                list.Items.Add(new EncounterItem { Name = selectedName });
                            });

                            // Set custom add button drawer
                            list.DrawAddButton = () => dropdown.Draw();

                            // Add reset button in footer
                            list.DrawFooter = () =>
                            {
                                if (GUILayout.Button("Reset to Defaults", GUILayout.Height(30f)))
                                {
                                    list.Items.Clear();
                                    list.Items.AddRange(defaultValue.Select(e => new EncounterItem { Name = e.Name }));
                                    entry.BoxedValue = list.Items;
                                }
                                if (GUILayout.Button("Save", GUILayout.Height(30f)))
                                {
                                    (entry as ConfigEntry<List<EncounterItem>>).Value = entry.BoxedValue as List<EncounterItem>;
                                }
                            };

                            _drawers[entry.Definition] = list;
                        }

                        list.Draw();
                        entry.BoxedValue = list.Items;
                    },
                    Order = order,
                    HideSettingName = false,
                    HideDefaultButton = true
                })
            );
        }
        // should only be called ONCE during mod initialization
        public static void Initialize(ConfigFile file)
        {
            TomlTypeConverter.AddConverter(typeof(List<EncounterItem>), BossItemListConverter.Create());
            TomlTypeConverter.AddConverter(typeof(List<BossItem>), BossItemListConverter.Create());

            IgnoreGauntlets = file.Bind("Settings", "Disable gauntlets", false, "Disable fight guantlets");

            // BossInfos: All bosses with scaling configuration (non-reorderable, no add/remove)
            var allBossItems = BossLists.AllBossNames
                .Where(name => name != "Bench") // Exclude benches from scaling config
                .Select(name => new BossItem
                {
                    Name = name,
                    Scaling = BossUtil.GetMultiplier(BossScalingData.GetScaling(name))
                })
                .ToList();

            BossInfos = CreateBossInfoEntry(
                file,
                "Boss Scaling",
                "Boss Health Scaling",
                "Configure health scaling for each boss",
                -1000,
                allBossItems);

            // Older builds could only serialize this list as an empty string, so a config written
            // by them loads back empty. Restore the defaults instead of silently running at 1x HP.
            if (BossInfos.Value is null || BossInfos.Value.Count == 0)
            {
                PopLogger.LogWarning("Boss Health Scaling was empty, restoring default values");
                BossInfos.Value = allBossItems
                    .Select(e => new BossItem { Name = e.Name, Scaling = e.Scaling })
                    .ToList();
            }

            // An existing cfg written before a game update (e.g. the Sea of Sorrow DLC) has
            // no entries for the newly added bosses. Backfill them so their HP is configurable
            // instead of silently falling back to 1f.
            var missingBossItems = allBossItems
                .Where(e => !BossInfos.Value.Any(x => x.Name == e.Name))
                .Select(e => new BossItem { Name = e.Name, Scaling = e.Scaling })
                .ToList();
            if (missingBossItems.Count > 0)
            {
                PopLogger.LogWarning($"Boss Health Scaling was missing {missingBossItems.Count} entries, adding defaults");
                BossInfos.Value = [.. BossInfos.Value, .. missingBossItems];
            }

            foreach (var boss_info in BossInfos.Value)
            {
                BossItemCache[boss_info.Name] = boss_info;
            }

            // P1Bosses: Orderable list of encounters (just names, no scaling)
            var defaultP1Encounters = BossLists.PharloomEncounters()
                .Select(e => new EncounterItem { Name = e.Name })
                .ToList();

            var defaultP2Encounters = BossLists.CitadelEncounters()
                .Select(e => new EncounterItem { Name = e.Name })
                .ToList();

            var defaultP3Encounters = BossLists.AbyssEncounters()
                .Select(e => new EncounterItem { Name = e.Name })
                .ToList();

            var defaultP4Encounters = BossLists.SeaOfSorrowEncounters()
                .Select(e => new EncounterItem { Name = e.Name })
                .ToList();

            P1Bosses = CreateEncounterListEntry(
                file,
                "Boss Order",
                "Pantheon of the Judge",
                "",
                2,
                defaultP1Encounters);
            P2Bosses = CreateEncounterListEntry(
                file,
                "Boss Order",
                "Pantheon of the Sinner",
                "",
                1,
                defaultP2Encounters);
            P3Bosses = CreateEncounterListEntry(
                file,
                "Boss Order",
                "Pantheon of the Void",
                "",
                0,
                defaultP3Encounters);
            P4Bosses = CreateEncounterListEntry(
                file,
                "Boss Order",
                "Pantheon of Sorrow",
                "",
                -1,
                defaultP4Encounters);
        }

        public static float GetScalingData(string bossName)
        {
            return BossItemCache.TryGetValue(bossName, out var bossItem) ? bossItem.Scaling : 1f;
        }

    }
}