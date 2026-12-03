using ChaosJack.Core.Blackjack.Player;
using System.Collections.Generic;

namespace ChaosJack.Core.Blackjack.Game
{
    public sealed record PlayerResult(int Index, IGamePlayable Player);
    public sealed record GameResult(IReadOnlyList<PlayerResult> Losers, IReadOnlyList<PlayerResult> Winners, IReadOnlyList<PlayerResult> Drawers);
    public sealed record MatchOutcome(GameResult MatchResult, bool IsGameOver);
}
