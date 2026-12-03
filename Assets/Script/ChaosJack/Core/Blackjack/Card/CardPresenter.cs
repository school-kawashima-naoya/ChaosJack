using LibCore.MVP;
using R3;

namespace ChaosJack.Core.Blackjack.Card
{
    public sealed class CardPresenter : PresenterBase<ICard, ICardView>
    {
        public CardPresenter(ICard model, ICardView view) : base(model, view)
        {
            view.Show(model.VisibleArt());
            SubscribeModelEventToView();
        }

        private void SubscribeModelEventToView()
        {
            // 今の面は Show で出したので、そのあとに裏返ったときだけ受け取る
            model.IsFaceDown.Skip(1).Subscribe(_ =>
            {
                view.TurnOverAsync(model.VisibleArt(), DisposeToken).Forget();
            }).RegisterTo(DisposeToken);
        }
    }
}
