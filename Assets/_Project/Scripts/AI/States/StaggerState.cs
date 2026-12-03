using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>Stunned after a strong hit. Interrupts attacks.</summary>
    public sealed class StaggerState : IState
    {
        private readonly Enemy enemy;
        private float timer;

        public StaggerState(Enemy enemy)
        {
            this.enemy = enemy;
        }

        public void Enter()
        {
            timer = enemy.Data.StaggerDuration;
            enemy.Animator.PlayLocomotion();
            enemy.Animator.SetStaggered(true);
        }

        public void Tick()
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                enemy.ChangeState(enemy.ChaseState);
            }
        }

        public void Exit()
        {
            enemy.Animator.SetStaggered(false);
        }
    }
}
