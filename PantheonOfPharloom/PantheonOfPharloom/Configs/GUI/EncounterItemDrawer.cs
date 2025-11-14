using UnityEngine;

namespace PantheonOfPharloom
{
    /// <summary>
    /// Simple drawer for EncounterItem that just displays the name
    /// </summary>
    public class EncounterItemDrawer
    {
        private VerticalReorderableList<EncounterItem> _list;

        public EncounterItemDrawer(VerticalReorderableList<EncounterItem> list)
        {
            _list = list;
        }

        public EncounterItem DrawElement(int index, Rect rect, EncounterItem item)
        {
            if (item == null) return item;

            _list.SetItemHeight(index, 30f);

            GUI.Box(rect, GUIContent.none);

            Rect labelRect = new Rect(rect.x + 10, rect.y + 7, rect.width - 20, 20);
            GUI.Label(labelRect, item.Name);

            return item;
        }
    }
}
