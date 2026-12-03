using LibCore.MVP;
using ObservableCollections;
using R3;

namespace ChaosJack.Core.Blackjack.Game.History
{
    public sealed class ResultHistoryPresenter : PresenterBase<ResultHistory, IResultHistoryView>
    {
        public ResultHistoryPresenter(ResultHistory model, IResultHistoryView view) : base(model, view)
        {
            foreach (var history in model.Histories)
            {
                view.CreateResultMatchView(history);
            }
            SubscribeModelEventToView();
        }

        private void SubscribeModelEventToView()
        {
            model.Histories.ObserveAdd().Subscribe(history =>
            {
                view.CreateResultMatchView(history.Value);
            }).RegisterTo(DisposeToken);
        }
    }
}
