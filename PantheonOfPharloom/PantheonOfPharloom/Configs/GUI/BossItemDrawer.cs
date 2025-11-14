using System.Collections.Generic;
using UnityEngine;

namespace PantheonOfPharloom
{
    public class BossItemDrawer
    {
        private Dictionary<int, bool> _expandedStates = new Dictionary<int, bool>();
        private Dictionary<int, string> _textFieldValues = new Dictionary<int, string>();
        private VerticalReorderableList<EncounterItem> _list;
        private ScalingSliderConfig _sliderConfig;

        private static readonly Color HeaderColor = new Color(0.3f, 0.3f, 0.3f, 1f);
        private static readonly Color BodyColor = new Color(0.25f, 0.25f, 0.25f, 1f);

        public BossItemDrawer(VerticalReorderableList<EncounterItem> list, ScalingSliderConfig sliderConfig)
        {
            _list = list;
            _sliderConfig = sliderConfig;
        }

        public EncounterItem DrawElement(int index, Rect rect, EncounterItem item)
        {
            if (item == null) return item;

            bool isBoss = item is BossItem;

            if (!_expandedStates.ContainsKey(index))
                _expandedStates[index] = false;

            bool isExpanded = _expandedStates[index];

            float baseHeight = 25f;
            float expandedHeight = (isExpanded && isBoss) ? 30f : 0f;
            float totalHeight = baseHeight + expandedHeight;
            _list.SetItemHeight(index, totalHeight);

            rect.height = totalHeight;

            Rect headerRect = new Rect(rect.x, rect.y, rect.width, baseHeight);
            Color originalColor = GUI.backgroundColor;
            GUI.backgroundColor = HeaderColor;
            GUI.Box(headerRect, GUIContent.none);
            GUI.backgroundColor = originalColor;

            if (isBoss)
            {
                Rect foldRect = new Rect(rect.x + 5, rect.y + 5, 20, 20);
                if (GUI.Button(foldRect, isExpanded ? "▼" : "▶"))
                {
                    _expandedStates[index] = !isExpanded;
                }

                Rect labelRect = new Rect(foldRect.xMax + 5, rect.y + 5, rect.width - 35, 20);
                GUI.Label(labelRect, item.Name);
            }
            else
            {
                Rect labelRect = new Rect(rect.x + 10, rect.y + 5, rect.width - 20, 20);
                GUI.Label(labelRect, item.Name);
            }

            if (isExpanded && isBoss)
            {
                var bossItem = item as BossItem;

                Rect bodyRect = new Rect(rect.x, rect.y + baseHeight, rect.width, expandedHeight);
                GUI.backgroundColor = BodyColor;
                GUI.Box(bodyRect, GUIContent.none);
                GUI.backgroundColor = originalColor;

                float contentY = rect.y + baseHeight + 5;
                float leftMargin = rect.x + 30;
                float contentWidth = rect.width - 40;

                Rect scalingLabelRect = new Rect(leftMargin, contentY, 100, 20);
                GUI.Label(scalingLabelRect, "Health Scaling");

                Rect sliderRect = new Rect(scalingLabelRect.xMax + 5, contentY, contentWidth - 190, 20);
                PopLogger.Log($"Drawing slider for {bossItem.Name} with current scaling {bossItem.Scaling}");
                float newScaling = GUI.HorizontalSlider(sliderRect, bossItem.Scaling, _sliderConfig.MinValue, _sliderConfig.MaxValue);
                // Initialize text field value if needed
                if (!_textFieldValues.ContainsKey(index))
                    _textFieldValues[index] = (bossItem.Scaling * 100).ToString("F2");

                Rect textFieldRect = new Rect(sliderRect.xMax + 5, contentY, 80, 20);
                string textValue = GUI.TextField(textFieldRect, _textFieldValues[index]);

                if (textValue != _textFieldValues[index])
                {
                    _textFieldValues[index] = textValue;
                    if (float.TryParse(textValue, out float parsedValue))
                    {
                        parsedValue = parsedValue / 100f;
                        parsedValue = Mathf.Clamp(parsedValue, _sliderConfig.MinValue, _sliderConfig.MaxValue);
                        newScaling = parsedValue;
                    }
                }

                if (newScaling != bossItem.Scaling)
                {
                    bossItem.Scaling = newScaling;
                    _textFieldValues[index] = (newScaling * 100).ToString("F2");
                }
            }

            return item;
        }

        public void ClearExpandedStates()
        {
            _expandedStates.Clear();
            _textFieldValues.Clear();
        }
    }
}
