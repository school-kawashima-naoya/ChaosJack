using LibCore.MVP;
using R3;

namespace ChaosJack.Core.Blackjack.Game
{
    public record NormalGameView(IMatchResultView Result, IBetChipView BetChip);

    public sealed class NormalGamePresenter : PresenterBase<IGame, NormalGameView>
    {
        public NormalGamePresenter(IGame model, NormalGameView view) : base(model, view)
        {
            SubscribeModelEventToView();
        }

        private void SubscribeModelEventToView()
        {
            model.OnMatchCompleted.Subscribe(result =>
            {
                view.Result.Show(result);
            }).RegisterTo(DisposeToken);

            model.BetChip.Subscribe(chip =>
            {
                view.BetChip.Show(chip);
            }).RegisterTo(DisposeToken);
        }
    }
}
