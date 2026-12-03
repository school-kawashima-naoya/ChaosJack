using ChaosJack.Core.Art;
using Cysharp.Threading.Tasks;
using System.Threading;

namespace ChaosJack.Core.Blackjack.Card
{
    public interface ICardView
    {
        public void Show(IArt art);
        public UniTaskVoid TurnOverAsync(IArt art, CancellationToken token);
    }
}
