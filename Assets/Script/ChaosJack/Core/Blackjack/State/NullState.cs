using LibCore;

namespace ChaosJack.Core.Blackjack.State
{
    /// <summary>
    /// 登録されていないキーで ChangeState されたときに入る State
    /// </summary>
    public sealed class NullState : BlackjackStateBase
    {
        public NullState(BlackjackContext context) : base(context)
        {
        }

        protected override void DoEnter()
        {
            LibCore.Debug.LogError("設定されていないStateに入っています");
        }

        protected override void DoExit()
        {
            LibCore.Debug.LogWarning("設定されていないStateを抜けました");
        }
    }
}
