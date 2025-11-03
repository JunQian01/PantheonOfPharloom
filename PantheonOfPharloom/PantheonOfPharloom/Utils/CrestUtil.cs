using System;
using System.Collections.Generic;
using System.Linq;
using GlobalSettings;

namespace PantheonOfPharloom
{
    public static class CrestUtil
    {
        private static string _previousCrest = null;

        public static void ChangeWithHudEffects(string name, bool removeTools = false)
        {
            BindOrbHudFrame.ForceNextInstant = true;
            ToolItemManager.AutoEquip(ToolItemManager.Instance.crestList.First(x => x.name == name), true, removeTools);
            BindOrbHudFrame.ForceNextInstant = false;
        }
        public static void Cursed()
        {
            _previousCrest = PlayerData.instance.CurrentCrestID;
            ChangeWithHudEffects(Gameplay.CursedCrest.name);
        }

        public static void Restore()
        {
            ChangeWithHudEffects(PlayerData.instance.PreviousCrestID);
        }

        public static Dictionary<string, List<string>> RemoveAllTools(Func<ToolItemType, bool> skip)
        {
            var removedTools = new Dictionary<string, List<string>>();
            foreach (var crest in ToolItemManager.GetAllCrests())
            {
                if (crest is null) continue;
                var slots = PlayerData.instance.ToolEquips.GetData(crest.name).Slots;
                if (slots is null) continue;
                removedTools[crest.name] = new();
                var new_info = new List<string>();
                PopLogger.Log($"Slots: {crest.name}, {string.Join(", ", slots.Select(x => x.EquippedTool ?? "Empty tool"))}");
                foreach (var slot in slots)
                {
                    var tool = ToolItemManager.GetToolByName(slot.EquippedTool);
                    if (tool is null || skip(tool.type))
                    {
                        new_info.Add(tool?.name ?? string.Empty);
                    }
                    else
                    {
                        new_info.Add(string.Empty);
                    }
                    removedTools[crest.name].Add(tool?.name ?? string.Empty);
                }
                PopLogger.Log($"New info for crest: {crest.name}, {new_info.Count}, {string.Join(", ", new_info)}");
                ToolItemManager.SetEquippedTools(crest.name, new_info);
            }
            return removedTools;
        }

        public static void RestoreAllTools(Dictionary<string, List<string>> removedTools, Func<ToolItemType, bool> skip)
        {
            foreach (var crest in ToolItemManager.GetAllCrests())
            {
                if (crest is null) continue;
                if (!removedTools.ContainsKey(crest.name)) continue;
                var old_info = removedTools[crest.name];
                var new_info = new List<string>();
                var slots = PlayerData.instance.ToolEquips.GetData(crest.name).Slots;

                if (slots.Count != old_info.Count)
                {
                    PopLogger.LogError("Tool equip data doesn't match..");
                }
                for (int i = 0; i < slots.Count; i++)
                {
                    var slot = slots[i];
                    var tool = ToolItemManager.GetToolByName(old_info[i]);
                    if (tool is null)
                    {
                        new_info.Add(slot.EquippedTool);
                    }
                    else
                    {
                        if (skip(tool.type))
                        {
                            new_info.Add(slot.EquippedTool);
                        }
                        else
                        {
                            new_info.Add(tool.name);
                        }
                    }
                }
                PopLogger.Log($"New info for {crest.name}: {string.Join(", ", new_info)}");
                ToolItemManager.SetEquippedTools(crest.name, new_info);
            }
        }
    }
}