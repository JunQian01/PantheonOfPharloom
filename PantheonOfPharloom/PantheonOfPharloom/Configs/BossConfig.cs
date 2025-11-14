using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Configuration;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace PantheonOfPharloom
{
    class BossItem
    {
        public string Name;
        public bool Expanded = false;

        public float Scaling = 0.5f;
        public float ScalingMin = 0.1f;
        public float ScalingMax = 5f;

        public override string ToString()
        {
            return Name;
        }
    }
    public static class BossConfig
    {
        public static ConfigEntry<bool> IgnoreGauntlets;
        private static VerticalReorderableList<BossItem> _list;
        public static void Initialize(ConfigFile file)
        {
            IgnoreGauntlets = file.Bind("Settings", "Disable gauntlets", false, "Disable fight guantlets");

            _list = new VerticalReorderableList<BossItem>(
                items:
                [
                    new BossItem { Name = "Moss Mother" },
                    new BossItem { Name = "Savage Beastfly" },
                    new BossItem { Name = "Lost Lace" },
                    new BossItem { Name = "GMS" }
                ],
                createItem: () => new BossItem { Name = "NewBoss" }
            )
            {
                drawElement = (i, rect, item) =>
                {
                    float baseHeight = 30f;
                    float expandedHeight = item.Expanded ? 30f : 0f;
                    _list.itemHeights[i] = baseHeight + expandedHeight;

                    // Use rect of full height
                    rect.height = _list.itemHeights[i];

                    // Draw background box covering full height
                    GUI.Box(rect, GUIContent.none);

                    // Foldout button
                    Rect foldRect = new Rect(rect.x + 5, rect.y + 5, 20, 20);
                    if (GUI.Button(foldRect, item.Expanded ? "▼" : "▶"))
                        item.Expanded = !item.Expanded;

                    // Label
                    Rect labelRect = new Rect(foldRect.xMax + 5, rect.y + 5, 100, 20);
                    GUI.Label(labelRect, item.Name);

                    // Expanded content inside the box
                    if (item.Expanded)
                    {
                        float contentY = rect.y + 30;
                        float leftMargin = rect.x + 30;
                        float contentWidth = rect.width - 40;

                        // Scaling label
                        Rect scalingLabelRect = new Rect(leftMargin, contentY, 100, 20);
                        GUI.Label(scalingLabelRect, "Health Scaling");

                        // Slider
                        Rect sliderRect = new Rect(scalingLabelRect.xMax + 5, contentY, contentWidth - 160, 20);
                        item.Scaling = GUI.HorizontalSlider(sliderRect, item.Scaling, item.ScalingMin, item.ScalingMax);

                        // Value box
                        Rect valueRect = new Rect(sliderRect.xMax + 5, contentY, 50, 20);
                        GUI.Box(valueRect, (item.Scaling * 100).ToString("F2"));
                    }

                    return item;
                }
            };
            var custom_boss_list = file.Bind("Boss List", "Bosses", "Boss1,Boss2,Boss3,Boss4",
                new ConfigDescription("List of bosses", null, new ConfigurationManagerAttributes { CustomDrawer = BossListDrawer, Order = -999, HideSettingName = true })
            );
        }

        static void BossListDrawer(ConfigEntryBase entry)
        {
            _list.Draw();
        }
    }
}