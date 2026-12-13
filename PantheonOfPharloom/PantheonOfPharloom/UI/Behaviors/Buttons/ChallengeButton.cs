using System.Collections;
using MonoMod.ModInterop;
using TMProOld;
using UnityEngine;

namespace PantheonOfPharloom
{
    public enum ChallengeMode
    {
        Normal,
        DoubleDamage,
        Hitless
    }
    public class ChallengeButton : MonoBehaviour
    {
        private static readonly int MODES = 3;
        private ChallengeMode _mode;

        private SpriteRenderer _icon;

        private TextMeshPro _type;

        private IconCounter _counter;

        public ChallengeMode Mode => _mode;

        void Start()
        {
            _icon = transform.Find("Main Quest/Group/Icon").gameObject.GetComponent<SpriteRenderer>();
            _type = transform.Find("Main Quest/Group/Text Type").gameObject.GetComponent<TextMeshPro>();
            _counter = transform.Find("Main Quest/Group/Amount Icons").gameObject.GetComponent<IconCounter>();
            _counter.gameObject.SetActive(true);
            SetMode(ChallengeMode.Normal);
            _counter.SetMaxComplete(3);
            _counter.SetCurrent(1);
            _counter.UpdateStates();
        }

        public void SetMode(ChallengeMode mode)
        {
            _mode = mode;
            switch (mode)
            {
                case ChallengeMode.Normal:
                    // _icon.material.color = Colors.Bronze;
                    _type.color = Colors.Bronze;
                    _type.text = Loc.T("ATTUNED", "调谐");
                    _counter.SetCurrent(1);
                    _counter.SetColor(Colors.Bronze);
                    break;
                case ChallengeMode.DoubleDamage:
                    // _icon.material.color = Colors.Silver;
                    _type.color = Colors.Silver;
                    _type.text = Loc.T("ASCENDED", "晋升");
                    _counter.SetCurrent(2);
                    _counter.SetColor(Colors.Silver);
                    break;
                case ChallengeMode.Hitless:
                    // _icon.material.color = Colors.Gold;
                    _type.color = Colors.Gold;
                    _type.text = Loc.T("RADIANT", "无上");
                    _counter.SetCurrent(3);
                    _counter.SetColor(Colors.Gold);
                    break;
            }
        }

        public static ChallengeMode NextDifficulty(ChallengeMode mode)
        {
            return (ChallengeMode)(((int)mode + 1) % MODES);
        }

        public static ChallengeMode PreviousDifficulty(ChallengeMode mode)
        {
            return (ChallengeMode)(((int)mode - 1 + MODES) % MODES);
        }
    }
}