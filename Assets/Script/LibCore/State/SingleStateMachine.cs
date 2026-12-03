using System.Collections.Generic;

namespace LibCore.State
{
    /// <summary>
    /// 単一のStateを管理するStateMachine
    /// </summary>
    public class SingleStateMachine<KeyT, StateT>
        where StateT : IState
    {
        private readonly IReadOnlyDictionary<KeyT, StateT> states;
        private readonly StateT nullState;
        private StateT current;

        public SingleStateMachine(KeyT initStateType, IReadOnlyDictionary<KeyT, StateT> states, StateT nullState = default)
        {
            this.states    = states   ;
            this.nullState = nullState;
            Enter(initStateType);
        }

        public void Update()
        {
            current.Update();
        }

        public void ChangeState(KeyT type)
        {
            Debug.Log("<color=green>State Exit: ", current.GetType().Name, "</color>");
            current.Exit();
            Enter(type);
        }

        // 登録されていないキーなら nullState に入る
        private void Enter(KeyT type)
        {
            current = states.TryGetValue(type, out var state) ? state : nullState;
            Debug.Log("<color=green>State Enter: ", current.GetType().Name, "</color>");
            current.Enter();
        }
    }
}
