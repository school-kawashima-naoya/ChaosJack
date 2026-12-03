using Alchemy.Inspector;
using ChaosJack.Core.Blackjack;
using ChaosJack.Core.Blackjack.CardDealer;
using ChaosJack.Core.Blackjack.Debug;
using ChaosJack.Core.Blackjack.Game;
using ChaosJack.Core.Blackjack.Game.History;
using ChaosJack.Core.Blackjack.Player;
using ChaosJack.Unity.Blackjack.Card;
using ChaosJack.Unity.Blackjack.CardDealer;
using ChaosJack.Unity.Blackjack.Debug;
using ChaosJack.Unity.Blackjack.Game;
using ChaosJack.Unity.Blackjack.Game.History;
using ChaosJack.Unity.Blackjack.Player;
using ChaosJack.Unity.Camera;
using ObservableCollections;
using System.Collections.Generic;
using UnityEngine;

namespace ChaosJack.Unity.Scene.View
{
    public sealed class BlackjackSceneView : ChaosJackViewBase, IBlackjackSceneView
    {
        private readonly ObservableList<PlayerView>     _playerViews          = new();
        [SerializeField] private List<Transform>        _playerSpawnPositions;
        [SerializeField] private CardViewFactory          _cardViewFactory       ;
        [SerializeField, AssetsOnly] private PlayerView _playerViewPrefab;
        [SerializeField] private Transform              _playerParent;
        [SerializeField] private CardDealerView         _cardDealerView     ;
        [SerializeField] private PlayerActionStateView  _playerActionStateView;
        [SerializeField] private MatchResultView         _matchResultView;
        [SerializeField] private ResultHistoryView      _gameResultHistoryView;
        [SerializeField] private BetChipView            _gameBetChipView;
        [SerializeField] private GameResultView         _gameResultView;
        [SerializeField] private Transform              _betChipPos;
        [SerializeField] private GameCameraView         _gameCameraView;

        [SerializeField] private GameDebugView _debugView;


        public INormalGameActionView      PlayerActionStateView => _playerActionStateView;
        public ICardDealerView            CardDealerView        => _cardDealerView;
        public IMatchResultView           MatchResultView       => _matchResultView;
        public IResultHistoryView         GameResultHistoryView => _gameResultHistoryView;
        public IBetChipView               BetChipView           => _gameBetChipView;
        public IGameResultView            GameResultView        => _gameResultView;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        public IGameDebugView             DebugView             => _debugView;
#endif

        private void Awake()
        {
            _cardDealerView       .Initialize(_playerViews);
            _playerActionStateView.Initialize();
            _matchResultView       .Initialize(_playerViews);
        }

        public IPlayerView CreatePlayerView()
        {
            var playerSpawnPos = _playerSpawnPositions[_playerViews.Count];
            var playerView = Instantiate(_playerViewPrefab, playerSpawnPos.position, Quaternion.identity);
            playerView.transform.SetParent(_playerParent, true);
            playerView.Initialize(_cardViewFactory, playerSpawnPos.rotation, _betChipPos.position, _gameCameraView);
            _playerViews.Add(playerView);
            return playerView;
        }
    }
}
