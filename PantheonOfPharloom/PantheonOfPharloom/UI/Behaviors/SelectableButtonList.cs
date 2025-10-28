using System;
using System.Collections.Generic;
using UnityEngine;

namespace PantheonOfPharloom
{
    public class SelectableButtonList : MonoBehaviour
    {
        public InventoryCursor InventoryCursor;
        public List<GameObject> Buttons = new List<GameObject>();
        public int SelectedIndex { get; private set; } = -1;
        public int ButtonCount => Buttons.Count;

        public GameObject SelectedButton => (SelectedIndex >= 0 && SelectedIndex < Buttons.Count) ? Buttons[SelectedIndex] : null;

        public event Action ButtonSelected;

        void Update()
        {
            if (GameManager.instance.inputHandler.inputActions.Down.WasPressed)
            {
                Next();
            }
            if (GameManager.instance.inputHandler.inputActions.Up.WasPressed)
            {
                Previous();
            }
        }
        public void Select()
        {
            for (int i = 0; i < Buttons.Count; i++)
            {
                if (Buttons[i].activeInHierarchy)
                {
                    Select(i);
                    break;
                }
            }
        }
        public void Select(int index)
        {
            if (index < 0 || index >= Buttons.Count)
                return;

            SelectedIndex = index;
            InventoryCursor.ResetClampedPos();
            InventoryCursor.SetTarget(Buttons[SelectedIndex].transform);
            ButtonSelected?.Invoke();
        }
        public void Next()
        {
            if (Buttons.Count == 0) return;

            var previousIndex = SelectedIndex;
            var nextIndex = (SelectedIndex + 1) % Buttons.Count;

            while (nextIndex != previousIndex && !Buttons[nextIndex].activeInHierarchy)
            {
                nextIndex = (nextIndex + 1) % Buttons.Count;
            }
            if (nextIndex == previousIndex)
            {
                return;
            }
            Select(nextIndex);
        }

        public void Previous()
        {
            if (Buttons.Count == 0) return;

            var previousIndex = SelectedIndex;
            var nextIndex = (SelectedIndex - 1 + Buttons.Count) % Buttons.Count;

            while (nextIndex != previousIndex && !Buttons[nextIndex].activeInHierarchy)
            {
                nextIndex = (nextIndex - 1 + Buttons.Count) % Buttons.Count;
            }
            if (nextIndex == previousIndex)
            {
                return;
            }
            Select(nextIndex);
        }
    }
}