using UnityEngine;
using System;
using System.Collections.Generic;

public class VerticalReorderableList<T>
{
    public List<T> items;
    public Func<T> createItem;
    public float defaultItemHeight = 26f;

    // Custom draw callback
    public Func<int, Rect, T, T> drawElement;

    private int? dragIndex;
    private Vector2 dragOffset;
    private Rect[] itemRects = [];
    private Rect[] originalItemRects = []; // Store positions before drag
    public float[] itemHeights = [];
    private int hoverInsertIndex = -1;

    public VerticalReorderableList(List<T> items, Func<T> createItem)
    {
        this.items = items ?? new List<T>();
        this.createItem = createItem ?? (() => default);
    }

    public void Draw()
    {
        Event e = Event.current;

        if (itemRects.Length != items.Count) itemRects = new Rect[items.Count];
        if (originalItemRects.Length != items.Count) originalItemRects = new Rect[items.Count];
        if (itemHeights.Length != items.Count) itemHeights = new float[items.Count];

        GUILayout.BeginVertical(GUI.skin.box);

        // Calculate visual indices based on drag position
        int[] visualOrder = GetVisualOrder();

        for (int visualIndex = 0; visualIndex < items.Count; visualIndex++)
        {
            int actualIndex = visualOrder[visualIndex];

            GUILayout.BeginHorizontal();

            // Reserve rect based on current item's height
            float height = itemHeights[actualIndex] > 0 ? itemHeights[actualIndex] : defaultItemHeight;
            Rect r = GUILayoutUtility.GetRect(0, height, GUILayout.ExpandWidth(true));
            itemRects[actualIndex] = r;

            // Draw placeholder if being dragged
            if (dragIndex.HasValue && dragIndex.Value == actualIndex)
            {
                GUI.Box(r, GUIContent.none, GUI.skin.box);
            }
            else
            {
                if (drawElement != null)
                    items[actualIndex] = drawElement(actualIndex, r, items[actualIndex]);
                else
                    GUI.Box(r, items[actualIndex]?.ToString() ?? "null", GUI.skin.box);
            }

            if (GUILayout.Button("✕", GUILayout.Width(24), GUILayout.Height(height)))
            {
                items.RemoveAt(actualIndex);
                GUILayout.EndHorizontal();
                GUILayout.EndVertical();
                return;
            }

            GUILayout.EndHorizontal();
        }

        if (GUILayout.Button("+ Add", GUILayout.Height(defaultItemHeight)))
            items.Add(createItem());

        GUILayout.EndVertical();

        // --- Drag handling ---
        if (e.type == EventType.MouseDown && e.button == 0)
        {
            for (int i = 0; i < itemRects.Length; i++)
            {
                if (itemRects[i].Contains(e.mousePosition))
                {
                    dragIndex = i;
                    dragOffset = e.mousePosition - itemRects[i].position;
                    // Store original positions when drag starts
                    for (int j = 0; j < itemRects.Length; j++)
                    {
                        originalItemRects[j] = itemRects[j];
                    }
                    e.Use();
                    break;
                }
            }
        }
        else if (e.type == EventType.MouseDrag && dragIndex.HasValue)
        {
            // Update hover position and request repaint
            hoverInsertIndex = GetDragInsertIndex(e.mousePosition);
            e.Use();
        }
        else if (e.type == EventType.MouseUp && e.button == 0 && dragIndex.HasValue)
        {
            int insertIndex = GetDragInsertIndex(e.mousePosition);
            MoveItem(dragIndex.Value, insertIndex);
            dragIndex = null;
            hoverInsertIndex = -1;
            e.Use();
        }

        // --- Repaint ---
        if (Event.current.type == EventType.Repaint && dragIndex.HasValue)
        {
            // Draw dragged item on top
            Rect baseRect = itemRects[dragIndex.Value];
            Vector2 pos = Event.current.mousePosition - dragOffset;
            float height = itemHeights[dragIndex.Value] > 0 ? itemHeights[dragIndex.Value] : defaultItemHeight;

            GUI.Box(new Rect(pos.x, pos.y, baseRect.width, height), items[dragIndex.Value]?.ToString() ?? "null", GUI.skin.button);
        }
    }

    private int[] GetVisualOrder()
    {
        int[] order = new int[items.Count];

        if (!dragIndex.HasValue || hoverInsertIndex < 0)
        {
            // No drag or invalid hover - return normal order
            for (int i = 0; i < items.Count; i++)
                order[i] = i;
            return order;
        }

        int dragIdx = dragIndex.Value;
        int targetIdx = Mathf.Clamp(hoverInsertIndex, 0, items.Count);

        // Build visual order by removing dragged item from original position
        // and inserting it at target position
        int writePos = 0;
        for (int i = 0; i < items.Count; i++)
        {
            if (i == dragIdx)
                continue; // Skip the dragged item

            if (writePos == targetIdx)
            {
                // Insert dragged item here
                order[writePos] = dragIdx;
                writePos++;
            }

            order[writePos] = i;
            writePos++;
        }

        // If target is at the end, add dragged item last
        if (targetIdx >= items.Count - 1 || writePos == targetIdx)
        {
            order[writePos] = dragIdx;
        }

        return order;
    }

    private int GetDragInsertIndex(Vector2 mousePos)
    {
        if (!dragIndex.HasValue || originalItemRects.Length == 0) return -1;

        float mouseY = mousePos.y;

        // Use original positions to determine insert index (prevents feedback loop)
        for (int i = 0; i < originalItemRects.Length; i++)
        {
            float centerY = originalItemRects[i].y + originalItemRects[i].height * 0.5f;
            if (mouseY < centerY)
            {
                return i;
            }
        }

        // If past all items, insert at end
        return items.Count;
    }

    private void MoveItem(int fromIndex, int toIndex)
    {
        if (fromIndex < 0 || fromIndex >= items.Count) return;
        if (toIndex < 0 || toIndex > items.Count) return;
        if (fromIndex == toIndex) return;

        T item = items[fromIndex];
        items.RemoveAt(fromIndex);

        // Adjust target index if we removed an item before it
        int insertAt = toIndex > fromIndex ? toIndex - 1 : toIndex;
        insertAt = Mathf.Clamp(insertAt, 0, items.Count);

        items.Insert(insertAt, item);
    }
}
