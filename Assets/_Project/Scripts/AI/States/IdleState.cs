using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>
    /// Rests for a while, then goes on patrol. A rest is not just standing: the enemy turns to look around,
    /// and sometimes feeds on the ground or groans. Notices the player when they come close,
    /// a little later while busy feeding.
    /// </summary>
    public sealed class IdleState : IState
    {
        private const float FeedingSenseMultiplier = 0.6f;
        private const float TurnSpeed = 70f;
        private static readonly Vector2 TurnInterval = new Vector2(1.5f, 4f);

        private readonly Enemy enemy;
        private float restTimer;
        private float actionTimer;
        private float turnTimer;
        private Quaternion lookRotation;

        public IdleState(Enemy enemy)
        {
            this.enemy = enemy;
        }

        public void Enter()
        {
            Vector2 rest = enemy.Data.PatrolRest;
            restTimer = Random.Range(rest.x, rest.y);
            actionTimer = 0f;
            lookRotation = enemy.transform.rotation;
            turnTimer = Random.Range(TurnInterval.x, TurnInterval.y);
            enemy.Animator.PlayLocomotion();

            if (!enemy.Data.IsBoss && Random.value < enemy.Data.IdleActionChance)
            {
                StartAction();
            }
        }

        public void Tick()
        {
            if (enemy.CanSeeTarget)
            {
                enemy.Notice();
                return;
            }

            if (actionTimer > 0f)
            {
                actionTimer -= Time.deltaTime;
                if (actionTimer <= 0f)
                {
                    enemy.SenseMultiplier = 1f;
                    enemy.Animator.PlayLocomotion();
                }

                return;
            }

            LookAround();

            restTimer -= Time.deltaTime;
            if (restTimer <= 0f && enemy.Data.PatrolRadius > 0f && !enemy.Data.IsBoss)
            {
                enemy.ChangeState(enemy.PatrolState);
            }
        }

        public void Exit()
        {
            enemy.SenseMultiplier = 1f;
        }

        private void StartAction()
        {
            EnemyAnimator.IdleAction action = enemy.Animator.PickIdleAction();
            float duration = enemy.Animator.PlayIdleAction(action);
            if (duration <= 0f)
            {
                return;
            }

            actionTimer = duration;
            // The rest lasts at least as long as the action, so it is never cut off by the patrol.
            restTimer = Mathf.Max(restTimer, duration);
            if (action == EnemyAnimator.IdleAction.Feed)
            {
                enemy.SenseMultiplier = FeedingSenseMultiplier;
            }
        }

        /// <summary>Now and then turns slowly to face somewhere else.</summary>
        private void LookAround()
        {
            turnTimer -= Time.deltaTime;
            if (turnTimer <= 0f)
            {
                turnTimer = Random.Range(TurnInterval.x, TurnInterval.y);
                lookRotation = Quaternion.Euler(0f, enemy.transform.eulerAngles.y + Random.Range(-90f, 90f), 0f);
            }

            enemy.transform.rotation = Quaternion.RotateTowards(
                enemy.transform.rotation, lookRotation, TurnSpeed * Time.deltaTime);
        }
    }
}
