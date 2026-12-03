namespace LibCore.State
{
    public interface IState
    {
        // Stateに入った際に呼び出される
        public void Enter();
        // Stateにいる間、毎フレーム呼び出される
        public void Update();
        // Stateから出る際に呼び出される
        public void Exit();
    }
}
