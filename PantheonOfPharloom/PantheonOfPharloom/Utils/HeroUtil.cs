using UnityEngine;

namespace PantheonOfPharloom.Utils
{
    public static class HeroUtil
    {
        public static void TeleportPlayerToCustomSpawn(Vector2 position)
        {
            HeroController.instance.transform.SetPosition2D(position);
            var pos = HeroController.instance.transform.position;
            GameManager.instance.cameraCtrl.SnapTo(pos.x, pos.y);
        }
    }
}