using System;
using System.Collections;
using System.Linq;

namespace PantheonOfPharloom
{
    enum PantheonType
    {
        Pharloom,
        Citadel,
        Abyss,
        Sorrow,
        Silksong
    };
    class PantheonChallengeAction : ToggleAction
    {
        public override bool CloseUI => true;
        public PantheonType pantheonType;


        public override IEnumerator Toggle()
        {
            AudioUtil.UIConfirm.PlayUI(transform);
            var isVoid = gameObject.GetComponent<PantheonSelectable>().IsVoid;

            switch (pantheonType)
            {
                case PantheonType.Pharloom:
                    BossRushController.SetupNewSequence([.. BossConfig.P1Bosses.Value.Select(x => BossRegistry.GetEncounterByName(x.Name))], true);
                    break;
                case PantheonType.Citadel:
                    BossRushController.SetupNewSequence([.. BossConfig.P2Bosses.Value.Select(x => BossRegistry.GetEncounterByName(x.Name))], true);
                    break;
                case PantheonType.Abyss:
                    BossRushController.SetupNewSequence([.. BossConfig.P3Bosses.Value.Select(x => BossRegistry.GetEncounterByName(x.Name))], true);
                    break;
                case PantheonType.Sorrow:
                    BossRushController.SetupNewSequence([.. BossConfig.P4Bosses.Value.Select(x => BossRegistry.GetEncounterByName(x.Name))], true);
                    break;
                case PantheonType.Silksong:
                    BossRushController.SetupNewSequence([.. BossConfig.AllEncounterNames.Select(x => BossRegistry.GetEncounterByName(x))], true);
                    break;
                default:
                    break;
            }
            yield return null;
        }

        public override IEnumerator Extra()
        {
            yield return null;
            gameObject.GetComponent<PantheonSelectable>().ToggleVoid();
        }
    }
}