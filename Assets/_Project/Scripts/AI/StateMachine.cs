namespace ProjectOaza.AI
{
    /// <summary>Runs exactly one state at a time. Shared by enemies and bosses.</summary>
    public sealed class StateMachine
    {
        public IState Current { get; private set; }

        public void ChangeState(IState next)
        {
            Current?.Exit();
            Current = next;
            Current.Enter();
        }

        public void Tick()
        {
            Current?.Tick();
        }
    }
}
