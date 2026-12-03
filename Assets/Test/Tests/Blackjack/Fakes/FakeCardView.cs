using ChaosJack.Core.Art;
using ChaosJack.Core.Blackjack.Card;
using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Threading;

namespace ChaosJack.Core.Blackjack.Tests.Fakes
{
    /// <summary>
    /// 渡された絵を覚えておくテスト用のカードの View
    /// </summary>
    public sealed class FakeCardView : ICardView
    {
        public IArt ShownArt { get; private set; }
        public List<IArt> TurnedOverArts { get; } = new();

        public void Show(IArt art)
        {
            ShownArt = art;
        }

        public UniTaskVoid TurnOverAsync(IArt art, CancellationToken token)
        {
            TurnedOverArts.Add(art);
            return default;
        }
    }
}
