using System;
using System.Threading;

namespace LibCore.MVP
{
    /// <summary>
    /// Presenter の基底クラス。Model と View を持ち、Dispose したときに購読を解く。
    /// 派生クラスは、自分のフィールドを代入し終えたコンストラクタの最後で購読し、DisposeToken に登録する
    /// </summary>
    public abstract class PresenterBase<ModelT, ViewT> : IDisposable
    {
        protected readonly ModelT model;
        protected readonly ViewT  view ;
        private readonly CancellationTokenSource disposeTokenSource = new();
        private bool isDisposed;

        protected CancellationToken DisposeToken => disposeTokenSource.Token;


        protected PresenterBase(
            ModelT model,
            ViewT  view)
        {
            this.model = model;
            this.view  = view;
        }

        public void Dispose()
        {
            if (isDisposed) return;
            isDisposed = true;

            disposeTokenSource.Cancel ();
            disposeTokenSource.Dispose();
        }
    }
}
