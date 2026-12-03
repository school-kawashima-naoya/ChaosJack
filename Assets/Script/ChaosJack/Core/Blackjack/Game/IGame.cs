using ChaosJack.Core.Blackjack.Chips;
using ChaosJack.Core.Blackjack.Player;
using Cysharp.Threading.Tasks;
using ObservableCollections;
using R3;
using System.Collections.Generic;
using System.Threading;

namespace ChaosJack.Core.Blackjack.Game
{
    public interface IGame : IGamePlayerManageable
    {
        public IReadOnlyList<IGamePlayable> InitPlayers { get; }
        public IReadOnlyObservableList<IGamePlayable> Players { get; }

        public ReadOnlyReactiveProperty<Chip> BetChip { get; }

        public Observable<IGamePlayable> OnTurnStarted    { get; }
        public Observable<IGamePlayable> OnBust           { get; }
        public Observable<GameResult>    OnMatchCompleted { get; }

        /// <summary>
        /// 参加に必要なチップを全員から払わせる
        /// </summary>
        public void StartChipReady();

        /// <summary>
        /// 全員に最初の手札を配る。1 枚ごとに配る演出が終わるのを待つ
        /// </summary>
        public UniTask DealInitialCardsAsync(CancellationToken token);

        /// <summary>
        /// 1 番目のプレイヤーから順に番を回し、勝負がつくまで進める。
        /// 誰かのチップが尽きていれば、返す結果の IsGameOver が true になる
        /// </summary>
        public UniTask<MatchOutcome> PlayMatchAsync(CancellationToken token);
    }
}
