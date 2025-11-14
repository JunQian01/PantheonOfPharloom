using UnityEngine;
using System;
using System.Collections.Generic;

// Vibe coded config UI component
/// <summary>
/// A reorderable list UI component with drag-and-drop support
/// </summary>
public class VerticalReorderableList<T>
{
    private int? _dragIndex;
    private Vector2 _dragOffset;
    private Rect[] _itemRects = [];
    private Rect[] _originalItemRects = []; // Store positions before drag
    private float[] _itemHeights = [];
    private int _hoverInsertIndex = -1;
    private Vector2 _scrollPosition = Vector2.zero;
    private Rect _scrollViewRect;

    /// <summary>
    /// The list of items to display (expose for serialization)
    /// </summary>
    public List<T> Items { get; set; }

    /// <summary>
    /// Function to create a new item when adding to the list
    /// </summary>
    public Func<T> CreateItem { get; set; }

    /// <summary>
    /// Default height for items that don't specify a custom height
    /// </summary>
    public float DefaultItemHeight { get; set; } = 26f;

    /// <summary>
    /// Custom draw callback for rendering each item
    /// </summary>
    public Func<int, Rect, T, T> DrawElement { get; set; }

    /// <summary>
    /// Custom draw callback for the add button (optional)
    /// If set, this replaces the default "+ Add" button
    /// </summary>
    public Action DrawAddButton { get; set; }

    /// <summary>
    /// Custom draw callback for footer content (drawn after add button)
    /// </summary>
    public Action DrawFooter { get; set; }

    /// <summary>
    /// Whether items can be reordered via drag and drop
    /// </summary>
    public bool AllowReordering { get; set; } = true;

    /// <summary>
    /// Whether to show the add button
    /// </summary>
    public bool ShowAddButton { get; set; } = true;

    /// <summary>
    /// Whether to show the remove (✕) buttons on items
    /// </summary>
    public bool ShowRemoveButtons { get; set; } = true;

    /// <summary>
    /// Maximum height of the scrollable area (0 means no scroll, show all items)
    /// </summary>
    public float MaxHeight { get; set; } = 400f;

    /// <summary>
    /// Auto-scroll speed when dragging near edges (pixels per frame)
    /// </summary>
    public float AutoScrollSpeed { get; set; } = 10f;

    public VerticalReorderableList(List<T> items, Func<T> createItem)
    {
        Items = items ?? new List<T>();
        CreateItem = createItem ?? (() => default);
    }

    /// <summary>
    /// Sets the height for a specific item at the given index
    /// </summary>
    public void SetItemHeight(int index, float height)
    {
        if (index >= 0 && index < _itemHeights.Length)
        {
            _itemHeights[index] = height;
        }
    }

    /// <summary>
    /// Gets the height for a specific item at the given index
    /// </summary>
    public float GetItemHeight(int index)
    {
        if (index >= 0 && index < _itemHeights.Length)
        {
            return _itemHeights[index];
        }
        return DefaultItemHeight;
    }

    public void Draw()
    {
        Event e = Event.current;

        if (_itemRects.Length != Items.Count) _itemRects = new Rect[Items.Count];
        if (_originalItemRects.Length != Items.Count) _originalItemRects = new Rect[Items.Count];
        if (_itemHeights.Length != Items.Count) _itemHeights = new float[Items.Count];

        GUILayout.BeginVertical(GUI.skin.box);

        // Calculate visual indices based on drag position
        int[] visualOrder = GetVisualOrder();

        // Begin scroll view
        float totalHeight = CalculateTotalHeight();
        float scrollHeight = MaxHeight > 0 && totalHeight > MaxHeight ? MaxHeight : totalHeight;

        _scrollPosition = GUILayout.BeginScrollView(_scrollPosition, GUILayout.Height(scrollHeight));

        for (int visualIndex = 0; visualIndex < Items.Count; visualIndex++)
        {
            int actualIndex = visualOrder[visualIndex];

            GUILayout.BeginHorizontal();

            // Reserve rect based on current item's height
            float height = _itemHeights[actualIndex] > 0 ? _itemHeights[actualIndex] : DefaultItemHeight;
            Rect r = GUILayoutUtility.GetRect(0, height, GUILayout.ExpandWidth(true));
            _itemRects[actualIndex] = r;

            // Draw placeholder if being dragged
            if (_dragIndex.HasValue && _dragIndex.Value == actualIndex)
            {
                GUI.Box(r, GUIContent.none, GUI.skin.box);
            }
            else
            {
                if (DrawElement != null)
                    Items[actualIndex] = DrawElement(actualIndex, r, Items[actualIndex]);
                else
                    GUI.Box(r, Items[actualIndex]?.ToString() ?? "null", GUI.skin.box);
            }

            if (ShowRemoveButtons && GUILayout.Button("✕", GUILayout.Width(24), GUILayout.Height(height)))
            {
                Items.RemoveAt(actualIndex);
                GUILayout.EndHorizontal();
                GUILayout.EndScrollView();
                GUILayout.EndVertical();
                return;
            }

            GUILayout.EndHorizontal();
        }

        // --- Drag handling (inside scroll view for correct coordinate space) ---
        if (AllowReordering && e.type == EventType.MouseDown && e.button == 0)
        {
            for (int i = 0; i < _itemRects.Length; i++)
            {
                // Only allow dragging from the header area (first 30 pixels)
                Rect headerRect = new Rect(_itemRects[i].x, _itemRects[i].y, _itemRects[i].width, 30f);
                if (headerRect.Contains(e.mousePosition))
                {
                    _dragIndex = i;
                    _dragOffset = e.mousePosition - _itemRects[i].position;
                    // Store original positions when drag starts
                    for (int j = 0; j < _itemRects.Length; j++)
                    {
                        _originalItemRects[j] = _itemRects[j];
                    }
                    e.Use();
                    break;
                }
            }
        }
        else if (e.type == EventType.MouseDrag && _dragIndex.HasValue)
        {
            // Update hover position and request repaint
            _hoverInsertIndex = GetDragInsertIndex(e.mousePosition);
            e.Use();
        }
        else if (e.type == EventType.MouseUp && e.button == 0 && _dragIndex.HasValue)
        {
            int insertIndex = GetDragInsertIndex(e.mousePosition);
            MoveItem(_dragIndex.Value, insertIndex);
            _dragIndex = null;
            _hoverInsertIndex = -1;
            e.Use();
        }

        // --- Repaint dragged item (inside scroll view) ---
        if (Event.current.type == EventType.Repaint && _dragIndex.HasValue)
        {
            // Draw dragged item on top, clamped to content bounds
            Rect baseRect = _itemRects[_dragIndex.Value];
            Vector2 pos = Event.current.mousePosition - _dragOffset;
            float height = _itemHeights[_dragIndex.Value] > 0 ? _itemHeights[_dragIndex.Value] : DefaultItemHeight;

            // Clamp position to stay within the content area
            float minY = 0;
            float maxY = totalHeight - height;
            pos.y = Mathf.Clamp(pos.y, minY, maxY);

            GUI.Box(new Rect(pos.x, pos.y, baseRect.width, height), Items[_dragIndex.Value]?.ToString() ?? "null", GUI.skin.button);
        }

        GUILayout.EndScrollView();

        if (ShowAddButton)
        {
            if (DrawAddButton != null)
            {
                // Use custom add button drawer if provided
                DrawAddButton();
            }
            else
            {
                // Default add button
                if (GUILayout.Button("+ Add", GUILayout.Height(DefaultItemHeight)))
                    Items.Add(CreateItem());
            }
        }

        // Draw custom footer if provided
        if (DrawFooter != null)
        {
            DrawFooter();
        }

        GUILayout.EndVertical();

        // Don't handle auto-scroll for now to avoid rect issues
        // Auto-scroll functionality disabled due to coordinate space complexity
    }

    private int[] GetVisualOrder()
    {
        int[] order = new int[Items.Count];

        if (!_dragIndex.HasValue || _hoverInsertIndex < 0)
        {
            // No drag or invalid hover - return normal order
            for (int i = 0; i < Items.Count; i++)
                order[i] = i;
            return order;
        }

        int dragIdx = _dragIndex.Value;
        int targetIdx = Mathf.Clamp(_hoverInsertIndex, 0, Items.Count);

        // Build visual order by removing dragged item from original position
        // and inserting it at target position
        int writePos = 0;
        for (int i = 0; i < Items.Count; i++)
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
        if (targetIdx >= Items.Count - 1 || writePos == targetIdx)
        {
            order[writePos] = dragIdx;
        }

        return order;
    }

    private int GetDragInsertIndex(Vector2 mousePos)
    {
        if (!_dragIndex.HasValue || _originalItemRects.Length == 0) return -1;

        float mouseY = mousePos.y;

        // Use original positions to determine insert index (prevents feedback loop)
        for (int i = 0; i < _originalItemRects.Length; i++)
        {
            float centerY = _originalItemRects[i].y + _originalItemRects[i].height * 0.5f;
            if (mouseY < centerY)
            {
                return i;
            }
        }

        // If past all items, insert at end
        return Items.Count;
    }

    private void MoveItem(int fromIndex, int toIndex)
    {
        if (fromIndex < 0 || fromIndex >= Items.Count) return;
        if (toIndex < 0 || toIndex > Items.Count) return;
        if (fromIndex == toIndex) return;

        T item = Items[fromIndex];
        Items.RemoveAt(fromIndex);

        // Adjust target index if we removed an item before it
        int insertAt = toIndex > fromIndex ? toIndex - 1 : toIndex;
        insertAt = Mathf.Clamp(insertAt, 0, Items.Count);

        Items.Insert(insertAt, item);
    }

    private float CalculateTotalHeight()
    {
        float total = 0f;
        for (int i = 0; i < Items.Count; i++)
        {
            total += _itemHeights[i] > 0 ? _itemHeights[i] : DefaultItemHeight;
        }
        return total;
    }

    private void HandleAutoScroll(Vector2 mousePosition)
    {
        if (_scrollViewRect.height <= 0) return;

        const float edgeThreshold = 5f; // Distance from edge to trigger auto-scroll
        float scrollTop = _scrollViewRect.yMin;
        float scrollBottom = _scrollViewRect.yMax;

        // Scroll up when near top edge
        if (mousePosition.y < scrollTop + edgeThreshold && mousePosition.y > scrollTop)
        {
            float distance = scrollTop + edgeThreshold - mousePosition.y;
            float scrollAmount = (distance / edgeThreshold) * AutoScrollSpeed;
            _scrollPosition.y = Mathf.Max(0, _scrollPosition.y - scrollAmount);
        }
        // Scroll down when near bottom edge
        else if (mousePosition.y > scrollBottom - edgeThreshold && mousePosition.y < scrollBottom)
        {
            float distance = mousePosition.y - (scrollBottom - edgeThreshold);
            float scrollAmount = (distance / edgeThreshold) * AutoScrollSpeed;
            float maxScroll = Mathf.Max(0, CalculateTotalHeight() - _scrollViewRect.height);
            _scrollPosition.y = Mathf.Min(maxScroll, _scrollPosition.y + scrollAmount);
        }
    }
}
