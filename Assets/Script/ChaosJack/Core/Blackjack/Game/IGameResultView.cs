using ChaosJack.Core.Blackjack.Player;
using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Threading;

namespace ChaosJack.Core.Blackjack.Game
{
    public interface IGameResultView
    {
        public UniTask ShowAsync(IReadOnlyList<IGamePlayable> players, CancellationToken token);
    }
}
