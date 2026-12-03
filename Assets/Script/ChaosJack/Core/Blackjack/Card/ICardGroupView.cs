namespace ChaosJack.Core.Blackjack.Card
{
    public interface ICardGroupView
    {
        public ICardView CreateCardView();
        public void ShowScore(CompositeCardScore score);
    }
}
