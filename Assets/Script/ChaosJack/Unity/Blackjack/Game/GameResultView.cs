using ChaosJack.Core.Blackjack.Game;
using ChaosJack.Core.Blackjack.Player;
using ChaosJack.Unity.Art;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using R3;
using R3.Triggers;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

namespace ChaosJack.Unity.Blackjack.Game
{
    public sealed class GameResultView : ChaosJackViewBase, IGameResultView
    {
        [SerializeField] private Button _titleButton;
        [SerializeField] private List<PlayerGameResultView> _resultPlaceFinishers;
        [SerializeField] private Transform _gameResultMoveTargetPos;
        [SerializeField] private float _gameResultMoveDuration_secs;



        public async UniTask ShowAsync(IReadOnlyList<IGamePlayable> players, CancellationToken token)
        {
            gameObject.SetActive(true);

            using var linkedCts = CreateLinkedTokenSource(token);

            await transform
                .DOMove(_gameResultMoveTargetPos.position, _gameResultMoveDuration_secs)
                .ToUniTask(cancellationToken: linkedCts.Token);

            for (int i = 0; i < players.Count; i++)
            {
                var player = players[i];
                _resultPlaceFinishers[i].Show(
                    player.PlayerArt.ToSprite(), 
                    player.Name,
                    player.Chip.CurrentValue);
            }

            await _titleButton.OnPointerClickAsObservable().FirstAsync(linkedCts.Token);
        }
    }
}
