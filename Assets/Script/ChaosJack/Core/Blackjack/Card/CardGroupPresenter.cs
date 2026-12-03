using LibCore.MVP;
using ObservableCollections;
using R3;

namespace ChaosJack.Core.Blackjack.Card
{
    public sealed class CardGroupPresenter : PresenterBase<CardGroup, ICardGroupView>
    {
        public CardGroupPresenter(CardGroup model, ICardGroupView view) : base(model, view)
        {
            for (int i = 0; i < model.Value.Count; i++)
            {
                AddCardPresenter(model.Value[i]);
            }
            SubscribeModelEventToView();
        }

        private void SubscribeModelEventToView()
        {
            model.Value.ObserveAdd().Subscribe(card =>
            {
                AddCardPresenter(card.Value);
                view.ShowScore(model.TotalScore);
            }).RegisterTo(DisposeToken);
        }

        private void AddCardPresenter(ICard card)
        {
            new CardPresenter(card, view.CreateCardView()).RegisterTo(DisposeToken);
        }
    }
}
