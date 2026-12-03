using Cysharp.Threading.Tasks;
using System.Threading;

namespace ChaosJack.Core.Blackjack.State
{
    public sealed class ChipReadyState : BlackjackStateBase
    {
        private const float WAIT_BEFORE_CHIP_READY_SECS = 0.3f;

        public ChipReadyState(BlackjackContext context) : base(context)
        {
        }

        protected override void DoEnter()
        {
            DoEnterAsync(ExitToken).Forget();
        }

        private async UniTaskVoid DoEnterAsync(CancellationToken token)
        {
            await UniTask.WaitForSeconds(WAIT_BEFORE_CHIP_READY_SECS, cancellationToken: token);

            context.Game.StartChipReady();
            context.OnChipReadyCompleted();
        }
    }
}
