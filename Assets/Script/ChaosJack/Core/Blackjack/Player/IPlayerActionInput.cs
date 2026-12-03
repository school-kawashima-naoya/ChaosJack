using Cysharp.Threading.Tasks;
using System.Threading;

namespace ChaosJack.Core.Blackjack.Player
{
    /// <summary>
    /// 人が操作するプレイヤーの行動を受け取る
    /// </summary>
    public interface IPlayerActionInput
    {
        public UniTask<PlayerAction> WaitActionAsync(IGamePlayable player, CancellationToken token);
    }
}
