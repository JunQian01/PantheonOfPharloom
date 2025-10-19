namespace PantheonOfPharloom
{
    class ShakraDeadNotification : BossEncounterCompleteNotification
    {
        void Start()
        {

            var control = GameObjectUtil.FindGameObjectFromScene("Mapper Spar NPC")?.LocateMyFSM("Dialogue");
            if (control is null)
            {
                PopLogger.LogError("couldnt find dialouge fsm for shakra");
                return;
            }
            var away = control.GetState("Away");
            away.InsertMethod(away.Actions.Length - 1, BossDead);
            PopLogger.Log("Patched Unravelled");
        }
    }
}