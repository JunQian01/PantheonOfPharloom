using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PantheonOfPharloom
{
    /// <summary>
    /// A filterable dropdown component for selecting items from a list
    /// </summary>
    public class FilterableDropdown
    {
        private bool _isOpen = false;
        private string _filterText = "";
        private Vector2 _scrollPosition = Vector2.zero;
        private List<string> _allItems;
        private List<string> _filteredItems;
        private Action<string> _onItemSelected;
        private const float DropdownHeight = 200f;
        private const float ItemHeight = 25f;

        public FilterableDropdown(List<string> items, Action<string> onItemSelected)
        {
            _allItems = items ?? new List<string>();
            _filteredItems = new List<string>(_allItems);
            _onItemSelected = onItemSelected;
        }

        /// <summary>
        /// Updates the available items list
        /// </summary>
        public void UpdateItems(List<string> items)
        {
            _allItems = items ?? new List<string>();
            ApplyFilter();
        }

        /// <summary>
        /// Draws the dropdown button and popup
        /// </summary>
        /// <param name="buttonText">Text to display on the button</param>
        /// <param name="buttonWidth">Width of the button</param>
        public void Draw(string buttonText = "+ Add Boss", float buttonWidth = 0f)
        {
            GUILayout.BeginHorizontal();

            // Button to toggle dropdown
            GUILayoutOption[] options = buttonWidth > 0
                ? new[] { GUILayout.Height(26f), GUILayout.Width(buttonWidth) }
                : new[] { GUILayout.Height(26f) };

            if (GUILayout.Button(buttonText, options))
            {
                _isOpen = !_isOpen;
                if (_isOpen)
                {
                    _filterText = "";
                    ApplyFilter();
                }
            }

            GUILayout.EndHorizontal();

            // Draw dropdown popup
            if (_isOpen)
            {
                DrawDropdownPopup();
            }
        }

        private void DrawDropdownPopup()
        {
            GUILayout.BeginVertical(GUI.skin.box);

            // Filter textbox
            GUILayout.BeginHorizontal();
            GUILayout.Label("Filter:", GUILayout.Width(50));
            string newFilter = GUILayout.TextField(_filterText, GUILayout.ExpandWidth(true));
            if (newFilter != _filterText)
            {
                _filterText = newFilter;
                ApplyFilter();
            }

            // Clear filter button
            if (GUILayout.Button("✕", GUILayout.Width(25)))
            {
                _filterText = "";
                ApplyFilter();
            }
            GUILayout.EndHorizontal();

            // Scrollable list of items
            _scrollPosition = GUILayout.BeginScrollView(
                _scrollPosition,
                GUILayout.Height(DropdownHeight)
            );

            if (_filteredItems.Count == 0)
            {
                GUILayout.Label("No matches found", GUILayout.Height(ItemHeight));
            }
            else
            {
                foreach (string item in _filteredItems)
                {
                    if (GUILayout.Button(item, GUILayout.Height(ItemHeight)))
                    {
                        _onItemSelected?.Invoke(item);
                        _isOpen = false;
                        _filterText = "";
                        ApplyFilter();
                        break; // Exit after selection
                    }
                }
            }

            GUILayout.EndScrollView();

            // Close button
            if (GUILayout.Button("Close", GUILayout.Height(25)))
            {
                _isOpen = false;
                _filterText = "";
                ApplyFilter();
            }

            GUILayout.EndVertical();
        }

        private void ApplyFilter()
        {
            if (string.IsNullOrEmpty(_filterText))
            {
                _filteredItems = new List<string>(_allItems);
            }
            else
            {
                _filteredItems = _allItems
                    .Where(item => item.IndexOf(_filterText, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();
            }

            // Reset scroll position when filter changes
            _scrollPosition = Vector2.zero;
        }

        /// <summary>
        /// Closes the dropdown if open
        /// </summary>
        public void Close()
        {
            _isOpen = false;
            _filterText = "";
            ApplyFilter();
        }

        /// <summary>
        /// Gets whether the dropdown is currently open
        /// </summary>
        public bool IsOpen => _isOpen;
    }
}
