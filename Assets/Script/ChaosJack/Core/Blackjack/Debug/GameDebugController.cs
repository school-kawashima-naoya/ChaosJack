#if UNITY_EDITOR || DEVELOPMENT_BUILD
using ChaosJack.Core.Blackjack.Chips;
using ChaosJack.Core.Blackjack.Game;
using ChaosJack.Core.Blackjack.Player;
using LibCore.MVP;
using ObservableCollections;
using R3;

namespace ChaosJack.Core.Blackjack.Debug
{
    public sealed class GameDebugController : PresenterBase<IGame, IGameDebugView>
    {
        public GameDebugController(IGame model, IGameDebugView view) : base(model, view)
        {
            for(int i = 0; i < model.Players.Count; i++)
            {
                AddPlayerView(model.Players[i], i);
            }
            SubscribeModelEventToView();
        }

        private void SubscribeModelEventToView()
        {
            model.Players.ObserveAdd().Subscribe(player =>
            {
                AddPlayerView(player.Value, player.Index);
            }).RegisterTo(DisposeToken);
        }

        private void AddPlayerView(IGamePlayable player, int index)
        {
            var playerView = view.CreateDebugPlayerView();
            playerView.Show(player.Name, player.PlayerArt, player.Chip.CurrentValue);

            playerView.OnClickAddChip.Subscribe(
                _ => model.Players[index].DEBUG_SET_CHIP(model.Players[index].Chip.CurrentValue + new Chip(20))).RegisterTo(DisposeToken);
            playerView.OnClickDecreaseChip.Subscribe(
                _ => model.Players[index].DEBUG_SET_CHIP(model.Players[index].Chip.CurrentValue - new Chip(20))).RegisterTo(DisposeToken);

            player.Chip.Subscribe(chip =>
            {
                playerView.ShowChip(chip);
            }).RegisterTo(DisposeToken);
        }
    }
}
#endif
