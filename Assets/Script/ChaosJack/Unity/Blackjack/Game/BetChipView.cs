using ChaosJack.Core.Blackjack.Chips;
using ChaosJack.Core.Blackjack.Game;
using ChaosJack.Unity.UI;
using UnityEngine;

namespace ChaosJack.Unity.Blackjack.Game
{
    public sealed class BetChipView : ChaosJackViewBase, IBetChipView
    {
        [SerializeField] private SpriteRenderer _renderer;
        [SerializeField] private CountUpText _betChipCount;

        
        public void Show(Chip chip)
        {
            _betChipCount.Show(chip.AsPrimitive());
        }
    }
}
