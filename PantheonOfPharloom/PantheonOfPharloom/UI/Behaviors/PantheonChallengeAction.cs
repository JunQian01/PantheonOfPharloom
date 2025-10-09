using System.Collections;
using System.Linq;

namespace PantheonOfPharloom
{
    enum PantheonType
    {
        Pharloom,
        Citadel,
        Abyss,
        Silksong
    };
    class PantheonChallengeAction : ToggleAction
    {
        public override bool CloseUI => true;
        public PantheonType pantheonType;
        public override IEnumerator Toggle()
        {
            switch (pantheonType)
            {
                case PantheonType.Pharloom:
                    BossRushController.SetupNewSequence(BossRegistry.PharloomEncounters.ToList(), true);
                    break;
                default:
                    break;
            }
            yield return null;
        }
    }
}