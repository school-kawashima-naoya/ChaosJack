using ChaosJack.Core.Art;
using ChaosJack.Core.Blackjack.Card;
using ChaosJack.Core.Blackjack.CardDealer;
using ChaosJack.Core.Blackjack.Chips;
using Cysharp.Threading.Tasks;
using R3;
using System.Threading;

namespace ChaosJack.Core.Blackjack.Player
{
    public interface IGamePlayable : ICardDealReceivable
    {
        public string                Name         { get; }
        public CardGroup             Cards        { get; }
        public IArt                  PlayerArt    { get; }
        public CompositeCardScore    Score        { get; }
        public Observable<Unit>      OnStartTurn  { get; }
        public Observable<Chip> OnBet        { get; }
        public ReadOnlyReactiveProperty<Chip> Chip { get; }
        /// <summary>
        /// 自分の番の次の行動を決める。人が操作するプレイヤーは input から受け取る
        /// </summary>
        public UniTask<PlayerAction> DecideActionAsync(IPlayerActionInput input, CancellationToken token);
        public void StartMatch();
        public void StartTurn(Chip requireChip);
        public void BetAction(Chip chip);
        public void WinMatch (Chip receiveChip);
        public void DrawMatch(Chip receiveChip);


#if UNITY_EDITOR || DEVELOPMENT_BUILD
        public void DEBUG_SET_CHIP    (Chip chip);
#endif
    }

    public interface IGamePlayableDealer : IGamePlayable, ICardDealer
    {
    }
}
