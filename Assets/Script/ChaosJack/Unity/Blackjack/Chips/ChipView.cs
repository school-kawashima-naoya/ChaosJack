using ChaosJack.Core.Blackjack.Chips;
using ChaosJack.Unity.UI;
using UnityEngine;

namespace ChaosJack.Unity.Blackjack.Chips
{
    public sealed class ChipView : ChaosJackViewBase
    {
        [SerializeField] private CountUpText _chipCount;


        public void Show(Chip chip)
        {
            _chipCount.Show(chip.AsPrimitive());
        }
    }
}
