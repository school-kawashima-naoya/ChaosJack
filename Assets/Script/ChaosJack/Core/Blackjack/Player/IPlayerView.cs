using ChaosJack.Core.Art;
using ChaosJack.Core.Blackjack.Card;
using ChaosJack.Core.Blackjack.Chips;
using Cysharp.Threading.Tasks;
using System.Threading;

namespace ChaosJack.Core.Blackjack.Player
{
    public interface IPlayerView
    {
        public ICardGroupView CardViews { get; }

        public void SetArt(IArt art);
        public void SetName(string name);
        public void ShowChip(Chip chip);
        public void ShowScore(CompositeCardScore totalScore);
        public void ShowTurn(bool isTurn);
        public UniTaskVoid PlayBetAsync(Chip betChip, CancellationToken token);
        public void PlayBlackjackEffect();
        public void PlayBustEffect();
    }
}
