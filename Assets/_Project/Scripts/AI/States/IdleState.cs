using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>Stands around for a while, then goes on patrol. Notices the player when they come close.</summary>
    public sealed class IdleState : IState
    {
        private readonly Enemy enemy;
        private float restTimer;

        public IdleState(Enemy enemy)
        {
            this.enemy = enemy;
        }

        public void Enter()
        {
            Vector2 rest = enemy.Data.PatrolRest;
            restTimer = Random.Range(rest.x, rest.y);
            enemy.Animator.PlayLocomotion();
        }

        public void Tick()
        {
            if (enemy.CanSeeTarget)
            {
                enemy.ChangeState(enemy.ChaseState);
                return;
            }

            restTimer -= Time.deltaTime;
            if (restTimer <= 0f && enemy.Data.PatrolRadius > 0f && !enemy.Data.IsBoss)
            {
                enemy.ChangeState(enemy.PatrolState);
            }
        }

        public void Exit()
        {
        }
    }
}
