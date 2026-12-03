using ChaosJack.Core.Blackjack.Player;
using System.Collections.Generic;

namespace ChaosJack.Core.Blackjack.Game.GameJudge
{
    public interface IGameJudge
    {
        bool TryGameJudge(IReadOnlyList<IGamePlayable> players, out GameResult result);
        GameResult MatchJudge(IReadOnlyCollection<IGamePlayable> players);
    }
}