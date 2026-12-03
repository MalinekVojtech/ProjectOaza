namespace ProjectOaza.AI
{
    /// <summary>Stands still until the player comes close.</summary>
    public sealed class IdleState : IState
    {
        private readonly Enemy enemy;

        public IdleState(Enemy enemy)
        {
            this.enemy = enemy;
        }

        public void Enter()
        {
            enemy.Animator.PlayLocomotion();
        }

        public void Tick()
        {
            if (enemy.HasLivingTarget && enemy.ToTarget.magnitude <= enemy.Data.DetectionRange)
            {
                enemy.ChangeState(enemy.ChaseState);
            }
        }

        public void Exit()
        {
        }
    }
}
