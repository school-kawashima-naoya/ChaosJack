using ChaosJack.Core.Blackjack.CardDealer;
using ChaosJack.Core.Blackjack.Debug;
using ChaosJack.Core.Blackjack.Game;
using ChaosJack.Core.Blackjack.Game.History;
using ChaosJack.Core.Blackjack.Player;

namespace ChaosJack.Core.Blackjack
{
    public interface IBlackjackSceneView
    {
        public ICardDealerView            CardDealerView { get; }
        public IPlayerView CreatePlayerView();


        public INormalGameActionView PlayerActionStateView { get; }
        public IMatchResultView      MatchResultView       { get; }
        public IGameResultView       GameResultView        { get; }
        public IResultHistoryView    GameResultHistoryView { get; }
        public IBetChipView          BetChipView           { get; }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        public IGameDebugView        DebugView             { get; }
#endif
    }
}
