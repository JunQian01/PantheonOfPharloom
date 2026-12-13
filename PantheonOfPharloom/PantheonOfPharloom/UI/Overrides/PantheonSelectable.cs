namespace PantheonOfPharloom
{
    public class PantheonSelectable : InventorySeletableWithName
    {
        public bool IsVoid { get; private set; } = false;
        public override string DisplayName => IsVoid ? displayName + Loc.T(" (Void)", "（虚空）") : displayName;
        public void ToggleVoid()
        {
            IsVoid = !IsVoid;
        }
    }
}