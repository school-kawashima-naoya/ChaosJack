using System.Threading;
using UnityEngine;

namespace LibUnity.MVP
{
    /// <summary>
    /// View の基底クラス。GameObject が壊されたら、View の中の非同期処理も止まるようにする
    /// </summary>
    public abstract class ViewBase : MonoBehaviour
    {
        /// <summary>
        /// 渡されたトークンか、GameObject の破棄のどちらかでキャンセルされるトークンを作る。使い終わったら Dispose する
        /// </summary>
        protected CancellationTokenSource CreateLinkedTokenSource(CancellationToken token)
        {
            return CancellationTokenSource.CreateLinkedTokenSource(token, destroyCancellationToken);
        }
    }
}
