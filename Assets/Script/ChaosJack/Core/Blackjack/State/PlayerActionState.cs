using Cysharp.Threading.Tasks;
using System.Threading;

namespace ChaosJack.Core.Blackjack.State
{
    public sealed class PlayerActionState : BlackjackStateBase
    {
        public PlayerActionState(BlackjackContext context) : base(context)
        {
        }

        protected override void DoEnter()
        {
            DoEnterAsync(ExitToken).Forget();
        }

        private async UniTaskVoid DoEnterAsync(CancellationToken token)
        {
            var outcome = await context.Game.PlayMatchAsync(token);
            context.OnMatchCompleted(outcome);
        }
    }
}
