using ChaosJack.Core.Blackjack.CardDealer;
using ChaosJack.Core.Blackjack.Debug;
using ChaosJack.Core.Blackjack.Game;
using ChaosJack.Core.Blackjack.Game.GameJudge;
using ChaosJack.Core.Blackjack.Game.History;
using ChaosJack.Core.Blackjack.Player;
using R3;
using System;
using System.Collections.Generic;
using System.Threading;

namespace ChaosJack.Core.Blackjack.State
{
    /// <summary>
    /// SceneのModelとViewがどちらも入っているContext
    /// </summary>
    public sealed class BlackjackContext
    {
        private readonly Action<BlackjackStateType> changeState;

        // Presenter
        private readonly PlayerGroupPresenter playerGroupPresenter;
        private readonly NormalGamePresenter  gamePresenter;
        private readonly ResultHistoryPresenter resultHistoryPresenter;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private readonly GameDebugController  debugController;
#endif

        private readonly ResultHistory       gameResultHistory;
        private readonly IGame               game;
        private readonly IBlackjackSceneView view;

        public IBlackjackSceneView View => view;
        public IGame Game => game;

        public BlackjackContext(
            IBlackjackSceneView view,
            GameRule gameRule,
            ResultHistory gameResultHistory,
            Action<BlackjackStateType> changeState,
            GameGetReadyContext getReadyContext,
            CancellationToken disposeToken)
        {
            this.view               = view;
            this.changeState        = changeState;
            this.gameResultHistory  = gameResultHistory;
            resultHistoryPresenter  = new(gameResultHistory, view.GameResultHistoryView);

            var dealerPlayer = getReadyContext.DealerPlayer;
            var players      = new List<IGamePlayable>(getReadyContext.Players)
            {
                dealerPlayer
            };
            foreach (var player in players)
            {
                player.StartMatch();
            }

            game = new NormalGame(
                players,
                gameRule,
                dealerPlayer,
                getReadyContext.CurrentSelectCardDeck.ResetClone(),
                new NormalBlackjackJudge(),
                new PlayerActionPresenter(view.PlayerActionStateView),
                new CardDealerPresenter  (view.CardDealerView),
                disposeToken);
            playerGroupPresenter = new PlayerGroupPresenter(game, new PlayerGroupView(view.CreatePlayerView));
            gamePresenter        = new NormalGamePresenter (game, new NormalGameView(view.MatchResultView, view.BetChipView));
            playerGroupPresenter  .RegisterTo(disposeToken);
            gamePresenter         .RegisterTo(disposeToken);
            resultHistoryPresenter.RegisterTo(disposeToken);

#if UNITY_EDITOR || DEVELOPMENT_BUILD
            debugController = new GameDebugController(game, view.DebugView);
            debugController.RegisterTo(disposeToken);
#endif
        }

        public void OnDealCardCompleted() => changeState(BlackjackStateType.PlayerAction);

        public void OnMatchCompleted(MatchOutcome outcome)
        {
            gameResultHistory.Add(outcome.MatchResult);

            if (outcome.IsGameOver)
            {
                changeState(BlackjackStateType.GameResult);
                return;
            }

            changeState(BlackjackStateType.MatchResult);
        }

        public void OnChipReadyCompleted()
        {
            changeState(BlackjackStateType.DealCard);
        }
    }
}
