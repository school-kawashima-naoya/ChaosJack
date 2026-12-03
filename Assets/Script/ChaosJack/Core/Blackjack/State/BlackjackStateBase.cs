using LibCore.State;
using System;
using System.Threading;

namespace ChaosJack.Core.Blackjack.State
{
    public abstract class BlackjackStateBase : StateBase<BlackjackContext>, IDisposable
    {
        private static readonly CancellationToken CANCELED_TOKEN = new(canceled: true);

        private readonly CancellationTokenSource disposeTokenSource;
        private          CancellationTokenSource exitTokenSource  ;
        private          bool                    isDisposed;

        protected BlackjackStateBase(BlackjackContext context) : base(context)
        {
            disposeTokenSource = new();
        }

        public void Dispose()
        {
            if (isDisposed) return;
            isDisposed = true;

            CancelExitToken();
            disposeTokenSource.Cancel ();
            disposeTokenSource.Dispose();
        }

        public override void Enter()
        {
            exitTokenSource = new CancellationTokenSource();
            DoEnter();
        }

        public override void Update()
        {
            DoUpdate();
        }

        public override void Exit()
        {
            CancelExitToken();
            DoExit();
        }

        private void CancelExitToken()
        {
            exitTokenSource?.Cancel ();
            exitTokenSource?.Dispose();
            exitTokenSource = null;
        }

        // 派生した State から使うもの
        protected IBlackjackSceneView View => context.View;
        protected CancellationToken DisposeToken => disposeTokenSource.Token;
        // State にいる間だけ有効なトークン。State の外で取ると、もうキャンセルされたトークンを返す
        protected CancellationToken ExitToken => exitTokenSource?.Token ?? CANCELED_TOKEN;

        protected abstract void DoEnter ();
        protected virtual  void DoUpdate() { }
        protected virtual  void DoExit  () { }
    }
}
