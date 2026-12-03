using ChaosJack.Core.Art;
using ChaosJack.Core.Blackjack.Card;
using ChaosJack.Core.Blackjack.Game;
using R3;

namespace ChaosJack.Core.Blackjack.Tests.Fakes
{
    /// <summary>
    /// 点数と表裏だけを持つテスト用のカード
    /// </summary>
    public sealed class FakeCard : ICard
    {
        private readonly CardScore score;
        private readonly ReactiveProperty<bool> isFaceDown;

        public FakeCard(int value, bool isFaceDown = false)
        {
            score           = new CardScore(value);
            this.isFaceDown = new ReactiveProperty<bool>(isFaceDown);
        }

        public IArt FrontArt { get; } = new FakeArt("front");
        public IArt BackArt  { get; } = new FakeArt("back");
        public ReadOnlyReactiveProperty<bool> IsFaceDown => isFaceDown;

        public ICard Copy()
        {
            return new FakeCard(score.AsPrimitive(), isFaceDown.Value);
        }

        public void OnReceived(IGamePlayerManageable game)
        {
        }

        // 本物のカードと同じく、呼ぶたびに表裏を入れ替える
        public void TurnOver()
        {
            isFaceDown.Value = !isFaceDown.Value;
        }

        public CompositeCardScore CompositeScore(CompositeCardScore composite)
        {
            composite.AddBasicScore(new(score, isFaceDown.Value));
            return composite;
        }
    }
}
