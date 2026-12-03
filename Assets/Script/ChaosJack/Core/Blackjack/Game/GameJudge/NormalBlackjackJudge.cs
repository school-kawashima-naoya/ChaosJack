using ChaosJack.Core.Blackjack.Chips;
using ChaosJack.Core.Blackjack.Player;
using System.Collections.Generic;
using System.Linq;

namespace ChaosJack.Core.Blackjack.Game.GameJudge
{
    public sealed class NormalBlackjackJudge : IGameJudge
    {
        public GameResult MatchJudge(IReadOnlyCollection<IGamePlayable> players)
        {
            var results = players
                .Select((p, i) => new PlayerResult(i, p))
                .ToList();

            var nonBusts = results
                .Where(r => !BlackjackRule.IsBust(r.Player.Score))
                .ToList();

            // 全員バーストしたら全員負け
            if (nonBusts.Count == 0)
            {
                return new GameResult(
                    results,
                    new List<PlayerResult>(),
                    new List<PlayerResult>()
                );
            }

            var maxScore = nonBusts.Max(r => BlackjackRule.BestScore(r.Player.Score));

            var topPlayers = nonBusts
                .Where(r => BlackjackRule.BestScore(r.Player.Score) == maxScore)
                .ToList();

            // 一番高い点数の人以外は、バーストした人も含めて全員負け
            var losers = results
                .Except(topPlayers)
                .ToList();

            // 一番高い点数の人が複数いたら、その人たちで引き分け
            if (topPlayers.Count > 1)
            {
                return new GameResult(
                    losers,
                    new List<PlayerResult>(),
                    topPlayers
                );
            }

            return new GameResult(
                losers,
                topPlayers,
                new List<PlayerResult>()
            );
        }

        public bool TryGameJudge(IReadOnlyList<IGamePlayable> players, out GameResult result)
        {
            // チップが 0 になったプレイヤーがいたらゲーム終了。その人が負けで、残りは全員勝ち
            // 番号は席の番号にしたいので、絞り込む前に付ける
            var losers = players
                .Select((p, i) => new PlayerResult(i, p))
                .Where(r => r.Player.Chip.CurrentValue <= new Chip(0))
                .ToList();

            if (losers.Count == 0)
            {
                result = null;
                return false;
            }

            var winners = players
                .Select((p, i) => new PlayerResult(i, p))
                .Where(r => !losers.Any(l => l.Player == r.Player))
                .ToList();

            result = new GameResult(
                losers,
                winners,
                new List<PlayerResult>()
            );

            return true;
        }
    }
}