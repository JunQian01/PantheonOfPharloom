namespace  PantheonOfPharloom.Game.Encounters
{
    public interface IEncounter
    {
        void SetupBeforeEnter();

        // these two will be called in the same scene
        void OnPlayerEnter();

        void OnPlayerExit();

        void TeardownAferExit();
    }
}