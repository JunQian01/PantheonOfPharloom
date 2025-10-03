using System.Numerics;
using UnityEngine;

namespace  PantheonOfPharloom
{
    public class InventorySeletableWithName : InventoryItemSelectableDirectional
    {
        public string displayName;
        public string description;

        public UnityEngine.Color? cursorGlow = Color.yellow;

        public override string DisplayName => displayName;
        public override string Description => description;

        public override UnityEngine.Color? CursorColor => cursorGlow;
    }
}