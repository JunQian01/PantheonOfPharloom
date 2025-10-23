namespace PantheonOfPharloom
{
    public class PantheonSelectable : InventorySeletableWithName
    {
        public bool IsVoid { get; private set; } = false;
        public override string DisplayName => IsVoid ? displayName + " (Void)" : displayName;
        public void ToggleVoid()
        {
            IsVoid = !IsVoid;
        }
    }
}