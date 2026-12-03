using ChaosJack.Core.Blackjack.Player;

namespace ChaosJack.Unity.Blackjack.Player
{
    public abstract class DealerPlayerDataBase : PlayerDataBase
    {
        public abstract IGamePlayableDealer CopyDealer();

        public sealed override IGamePlayable CopyPlayer() => CopyDealer();
    }
}
