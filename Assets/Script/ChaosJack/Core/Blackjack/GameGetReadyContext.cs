using ChaosJack.Core.Blackjack.CardDeck;
using ChaosJack.Core.Blackjack.Player;
using LibCore;
using R3;
using System.Collections.Generic;

namespace ChaosJack.Core.Blackjack
{
    public sealed class GameGetReadyContext
    {
        private readonly IReadOnlyList<IGamePlayable> players;
        private readonly IReadOnlyList<ICardDeck> selectableCardDecks;
        private readonly IReadOnlyList<IGamePlayableDealer> selectableDealerPlayers;
        private Selection<ICardDeck>           currentSelectCardDeck;
        private Selection<IGamePlayableDealer> dealerPlayer;


        private readonly Subject<Unit> onReadyStateCompleted = new();

        public IReadOnlyList<IGamePlayable> Players               => players;
        public IReadOnlyList<ICardDeck>           SelectableCardDecks     => selectableCardDecks;
        public IReadOnlyList<IGamePlayableDealer> SelectableDealerPlayers => selectableDealerPlayers;
        public ICardDeck                    CurrentSelectCardDeck => currentSelectCardDeck.Value;
        public IGamePlayableDealer          DealerPlayer          => dealerPlayer.Value;
        public Observable<Unit>             OnReadyStateCompleted => onReadyStateCompleted;



        public GameGetReadyContext(
            IReadOnlyList<IGamePlayable> players,
            IReadOnlyList<IGamePlayableDealer> selectableDealerPlayers,
            IReadOnlyList<ICardDeck> selectableCardDecks)
        {
            this.players                 = players;
            this.selectableDealerPlayers = selectableDealerPlayers;
            this.selectableCardDecks     = selectableCardDecks;
        }

        public void SelectCardDeck(ICardDeck cardDeck)
        {
            currentSelectCardDeck = Selection<ICardDeck>.Of(cardDeck);
            TryCompleteReadyState();
        }

        public void SelectDealerPlayer(IGamePlayableDealer dealerPlayer)
        {
            this.dealerPlayer = Selection<IGamePlayableDealer>.Of(dealerPlayer);
            TryCompleteReadyState();
        }

        private void TryCompleteReadyState()
        {
            if (!currentSelectCardDeck.IsSelected || !dealerPlayer.IsSelected)
                return;

            onReadyStateCompleted.OnNext(Unit.Default);
        }
    }
}
