using ChaosJack.Core.Blackjack.Chips;
using ChaosJack.Core.Blackjack.Player;
using System.Collections.Generic;

namespace ChaosJack.Core.Blackjack.Game
{
    public sealed class ChipReadyService
    {
        private readonly IReadOnlyList<IGamePlayable> players;

        public ChipReadyService(IReadOnlyList<IGamePlayable> players)
        {
            this.players = players;
        }

        /// <summary>
        /// 参加に必要なチップとして、全員に betChip ずつ賭けさせる
        /// </summary>
        public void Execute(Chip betChip)
        {
            foreach (var player in players)
            {
                player.BetAction(betChip);
            }
        }
    }
}
