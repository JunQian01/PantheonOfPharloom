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
                    BossRushController.SetupNewSequence(BossLists.PharloomEncounters.ToList(), true);
                    break;
                case PantheonType.Citadel:
                    BossRushController.SetupNewSequence(BossLists.CitadelEncounters.ToList(), true);
                    break;
                case PantheonType.Abyss:
                    BossRushController.SetupNewSequence(BossLists.AbyssEncounters.ToList(), true);
                    break;
                case PantheonType.Silksong:
                    BossRushController.SetupNewSequence(BossLists.SilksongEncounters.ToList(), true);
                    break;
                default:
                    break;
            }
            yield return null;
        }
    }
}