using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>Runs to the player and attacks as soon as it can.</summary>
    public sealed class ChaseState : IState
    {
        private const float RepathInterval = 0.15f;

        private readonly Enemy enemy;
        private float repathTimer;

        public ChaseState(Enemy enemy)
        {
            this.enemy = enemy;
        }

        public void Enter()
        {
            repathTimer = 0f;
            enemy.Agent.isStopped = false;
            enemy.Animator.PlayLocomotion();
        }

        public void Tick()
        {
            bool isLost = !enemy.IsRelentless && enemy.ToTarget.magnitude > enemy.Data.LoseRange;
            if (!enemy.HasLivingTarget || isLost)
            {
                enemy.ChangeState(enemy.IdleState);
                return;
            }

            if (enemy.TrySelectAttack())
            {
                enemy.ChangeState(enemy.AttackState);
                return;
            }

            repathTimer -= Time.deltaTime;
            if (repathTimer <= 0f)
            {
                repathTimer = RepathInterval;
                enemy.Agent.SetDestination(enemy.Target.transform.position);
            }
        }

        public void Exit()
        {
            enemy.Agent.isStopped = true;
            enemy.Agent.velocity = Vector3.zero;
        }
    }
}
