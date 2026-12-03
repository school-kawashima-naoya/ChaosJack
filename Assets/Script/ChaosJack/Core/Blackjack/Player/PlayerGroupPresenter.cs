using ChaosJack.Core.Blackjack.Game;
using LibCore.MVP;
using ObservableCollections;
using R3;
using System;

namespace ChaosJack.Core.Blackjack.Player
{
    public record PlayerGroupView(Func<IPlayerView> CreatePlayerView);

    public sealed class PlayerGroupPresenter : PresenterBase<IGame, PlayerGroupView>
    {
        public PlayerGroupPresenter(
            IGame           game,
            PlayerGroupView view) : base(game, view)
        {
            for (int i = 0; i < model.Players.Count; i++)
            {
                AddPlayerView(model.Players[i]);
            }
            SubscribeModelEventToView();
        }

        private void SubscribeModelEventToView()
        {
            model.Players.ObserveAdd().Subscribe(player =>
            {
                AddPlayerView(player.Value);
            }).RegisterTo(DisposeToken);
        }

        private void AddPlayerView(IGamePlayable player)
        {
            new PlayerPresenter(player, model, view.CreatePlayerView()).RegisterTo(DisposeToken);
        }
    }
}
