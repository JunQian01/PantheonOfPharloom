using System;
using System.Collections.Generic;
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
                ConvertToString = (obj, type) =>
                {
                    if (obj is not List<EncounterItem> encounterList || encounterList.Count == 0)
                        return string.Empty;

                    // Format: "Name1:Scaling1;Name2:Scaling2;Name3" (no scaling for regular encounters)
                    return string.Join(";", encounterList.Select(encounter =>
                    {
                        if (encounter is BossItem boss)
                            return $"{boss.Name}:{boss.Scaling:F2}";
                        else
                            return encounter.Name;
                    }));
                },

                ConvertToObject = (str, type) =>
                {
                    if (string.IsNullOrWhiteSpace(str))
                        return new List<EncounterItem>();

                    var encounterList = new List<EncounterItem>();

                    // Split by semicolon to get individual entries
                    var entries = str.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);

                    foreach (var entry in entries)
                    {
                        // Each entry format: "Name:Scaling" (BossItem) or just "Name" (EncounterItem)
                        var parts = entry.Trim().Split(new[] { ':' }, 2);

                        if (parts.Length > 0 && !string.IsNullOrWhiteSpace(parts[0]))
                        {
                            // If has scaling, create BossItem, otherwise create base EncounterItem
                            if (parts.Length > 1 && float.TryParse(parts[1].Trim(), out float scaling))
                            {
                                encounterList.Add(new BossItem
                                {
                                    Name = parts[0].Trim(),
                                    Scaling = scaling
                                });
                            }
                            else
                            {
                                encounterList.Add(new EncounterItem
                                {
                                    Name = parts[0].Trim()
                                });
                            }
                        }
                    }

                    return encounterList;
                }
            };
        }
    }
}
