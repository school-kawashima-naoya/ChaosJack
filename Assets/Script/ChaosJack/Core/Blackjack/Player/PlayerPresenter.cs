using ChaosJack.Core.Blackjack.Card;
using ChaosJack.Core.Blackjack.Chips;
using ChaosJack.Core.Blackjack.Game;
using LibCore.MVP;
using R3;
using System.Linq;

namespace ChaosJack.Core.Blackjack.Player
{
    public sealed class PlayerPresenter : PresenterBase<IGamePlayable, IPlayerView>
    {
        private readonly CardGroupPresenter cardGroupPresenter;


        public PlayerPresenter(
            IGamePlayable model,
            IGame         game,
            IPlayerView   view) : base(model, view)
        {
            cardGroupPresenter = new(model.Cards, view.CardViews);
            cardGroupPresenter.RegisterTo(DisposeToken);
            view.SetArt(model.PlayerArt);
            view.SetName(model.Name);
            SubscribeModelEventToView();
            SubscribeGameEventToView(game);
        }

        private void SubscribeModelEventToView()
        {
            // 払った額が 0 でも OnBet は来るので、チップが動くときだけ演出する
            model.OnBet
                .Where(betChip => betChip > new Chip(0))
                .Subscribe(betChip =>
                {
                    view.PlayBetAsync(betChip, DisposeToken).Forget();
                }).RegisterTo(DisposeToken);

            model.OnStartTurn.Subscribe(_ =>
            {
                view.ShowScore(model.Cards.TotalScore);

                if (model.Cards.TotalScore.VisibleScores().Contains(BlackjackRule.BlackjackScore))
                {
                    view.PlayBlackjackEffect();
                }
            }).RegisterTo(DisposeToken);

            // ReactiveProperty は購読したときに今の値も届くので、最初の表示もこれで行う
            model.Chip.Subscribe(chip =>
            {
                view.ShowChip(chip);
            }).RegisterTo(DisposeToken);
        }

        private void SubscribeGameEventToView(IGame game)
        {
            Observable.Merge(
                    game.OnTurnStarted   .Select(player => player == model),
                    game.OnMatchCompleted.Select(_      => false))
                .Subscribe(view.ShowTurn)
                .RegisterTo(DisposeToken);

            game.OnBust
                .Where(player => player == model)
                .Subscribe(_ => view.PlayBustEffect())
                .RegisterTo(DisposeToken);
        }
    }
}
