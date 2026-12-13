using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BepInEx.Configuration;

namespace PantheonOfPharloom
{
    public static class BossItemListConverter
    {
        public static TypeConverter Create()
        {
            return new TypeConverter
            {
                ConvertToString = (obj, type) => obj switch
                {
                    List<BossItem> bosses => Serialize(bosses),
                    List<EncounterItem> encounters => Serialize(encounters),
                    _ => string.Empty,
                },

                // BepInEx resolves the converter by the declared entry type, so the object we
                // return has to be assignable to that exact type. List<T> is invariant, which
                // means List<BossItem> cannot be returned as List<EncounterItem> and vice versa.
                ConvertToObject = (str, type) =>
                    type == typeof(List<BossItem>)
                        ? ParseBossItems(str)
                        : ParseEncounterItems(str),
            };
        }

        /// <summary>
        /// Format: "Name1:Scaling1;Name2:Scaling2;Name3" (no scaling for plain encounters).
        /// </summary>
        private static string Serialize(IEnumerable<EncounterItem> encounters)
        {
            var entries = encounters
                .Where(e => e is not null && !string.IsNullOrWhiteSpace(e.Name))
                .Select(e => e is BossItem boss
                    ? $"{boss.Name.Trim()}:{boss.Scaling.ToString("F2", CultureInfo.InvariantCulture)}"
                    : e.Name.Trim());

            return string.Join(";", entries);
        }

        private static List<BossItem> ParseBossItems(string str)
        {
            var bosses = new List<BossItem>();
            foreach (var (name, scaling) in SplitEntries(str))
            {
                bosses.Add(new BossItem { Name = name, Scaling = scaling ?? 1f });
            }
            return bosses;
        }

        private static List<EncounterItem> ParseEncounterItems(string str)
        {
            var encounters = new List<EncounterItem>();
            foreach (var (name, scaling) in SplitEntries(str))
            {
                encounters.Add(scaling.HasValue
                    ? new BossItem { Name = name, Scaling = scaling.Value }
                    : new EncounterItem { Name = name });
            }
            return encounters;
        }

        private static IEnumerable<(string Name, float? Scaling)> SplitEntries(string str)
        {
            if (string.IsNullOrWhiteSpace(str))
            {
                yield break;
            }

            foreach (var entry in str.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var parts = entry.Trim().Split(new[] { ':' }, 2);

                var name = parts[0].Trim();
                if (name.Length == 0)
                {
                    continue;
                }

                float? scaling = null;
                if (parts.Length > 1 &&
                    float.TryParse(parts[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed))
                {
                    scaling = parsed;
                }

                yield return (name, scaling);
            }
        }
    }
}
