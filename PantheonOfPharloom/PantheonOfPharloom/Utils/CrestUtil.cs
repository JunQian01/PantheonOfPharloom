using System.Linq;
using GlobalSettings;

namespace PantheonOfPharloom
{
    public static class CrestUtil
    {
        private static string _previousCrest = null;

        public static void ChangeWithHudEffects(string name, bool removeTools = false)
        {
            BindOrbHudFrame.ForceNextInstant = true;
            ToolItemManager.AutoEquip(ToolItemManager.Instance.crestList.First(x => x.name == name), true, removeTools);
            BindOrbHudFrame.ForceNextInstant = false;
        }
        public static void Cursed()
        {
            _previousCrest = PlayerData.instance.CurrentCrestID;
            ChangeWithHudEffects(Gameplay.CursedCrest.name);
        }

        public static void Restore()
        {
            ChangeWithHudEffects(PlayerData.instance.PreviousCrestID);
        }
    }
}