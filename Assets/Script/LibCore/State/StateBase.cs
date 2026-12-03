namespace LibCore.State
{
    public abstract class StateBase<ContextT> : IState
    {
        protected readonly ContextT context;

        public StateBase(ContextT context)
        {
            this.context = context;
        }

        public abstract void Enter ();
        public abstract void Update();
        public abstract void Exit  ();
    }
}
