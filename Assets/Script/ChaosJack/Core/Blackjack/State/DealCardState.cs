using Cysharp.Threading.Tasks;
using System.Threading;

namespace ChaosJack.Core.Blackjack.State
{
    public sealed class DealCardState : BlackjackStateBase
    {
        public DealCardState(BlackjackContext context) : base(context)
        {
        }

        protected override void DoEnter()
        {
            DoEnterAsync(ExitToken).Forget();
        }

        private async UniTaskVoid DoEnterAsync(CancellationToken token)
        {
            await context.Game.DealInitialCardsAsync(token);
            context.OnDealCardCompleted();
        }
    }
}
