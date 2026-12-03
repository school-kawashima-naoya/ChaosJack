using ChaosJack.Core.Blackjack.Card;
using ChaosJack.Core.Blackjack.Game;
using Cysharp.Threading.Tasks;
using System.Threading;

namespace ChaosJack.Core.Blackjack.Player
{
    /// <summary>
    /// 自分の番の次の行動の決め方
    /// </summary>
    public interface IActionDecider
    {
        public UniTask<PlayerAction> DecideAsync(IGamePlayable player, IPlayerActionInput input, CancellationToken token);
    }

    /// <summary>人が操作する。行動は input から受け取る</summary>
    public sealed class InputActionDecider : IActionDecider
    {
        public UniTask<PlayerAction> DecideAsync(IGamePlayable player, IPlayerActionInput input, CancellationToken token)
            => input.WaitActionAsync(player, token);
    }

    /// <summary>点数が standScore に届くまで引く</summary>
    public sealed class StandAtScoreDecider : IActionDecider
    {
        private readonly CardScore standScore;

        public StandAtScoreDecider(CardScore standScore)
        {
            this.standScore = standScore;
        }

        public UniTask<PlayerAction> DecideAsync(IGamePlayable player, IPlayerActionInput input, CancellationToken token)
        {
            return UniTask.FromResult<PlayerAction>(
                standScore <= BlackjackRule.BestScore(player.Score) ? new PlayerAction.Stand() : new PlayerAction.Hit());
        }
    }

    public sealed class AlwaysHitDecider : IActionDecider
    {
        public UniTask<PlayerAction> DecideAsync(IGamePlayable player, IPlayerActionInput input, CancellationToken token)
            => UniTask.FromResult<PlayerAction>(new PlayerAction.Hit());
    }
}
