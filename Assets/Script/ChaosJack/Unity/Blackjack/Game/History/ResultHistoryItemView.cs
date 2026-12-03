using Alchemy.Inspector;
using ChaosJack.Core.Blackjack.Game;
using ChaosJack.Unity.Art;
using System.Collections.Generic;
using UnityEngine;

namespace ChaosJack.Unity.Blackjack.Game.History
{
    public sealed class ResultHistoryItemView : ChaosJackViewBase
    {
        [SerializeField] private List<PlayerMatchResultView> _playerViews = new();
        [SerializeField] private RectTransform _playerMatchResultViewParent;
        [SerializeField, AssetsOnly] private PlayerMatchResultView _playerMatchResultViewPrefab;


        public void Show(GameResult result)
        {
            foreach(var winner in result.Winners)
            {
                var playerResultView = Instantiate(_playerMatchResultViewPrefab, _playerMatchResultViewParent);
                playerResultView.ShowWin(new (winner.Player.PlayerArt.ToSprite(), winner.Player.Name, winner.Player.Chip.CurrentValue));
                _playerViews.Add(playerResultView);
            }

            foreach(var loser in result.Losers)
            {
                var playerResultView = Instantiate(_playerMatchResultViewPrefab, _playerMatchResultViewParent);
                playerResultView.ShowLose(new (loser.Player.PlayerArt.ToSprite(), loser.Player.Name, loser.Player.Chip.CurrentValue));
                _playerViews.Add(playerResultView);
            }

            foreach(var drawer in result.Drawers)
            {
                var playerResultView = Instantiate(_playerMatchResultViewPrefab, _playerMatchResultViewParent);
                playerResultView.ShowDraw(new (drawer.Player.PlayerArt.ToSprite(), drawer.Player.Name, drawer.Player.Chip.CurrentValue));
                _playerViews.Add(playerResultView);
            }
        }
    }
}
