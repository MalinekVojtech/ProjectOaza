using UnityEngine;
using UnityEngine.AI;

namespace ProjectOaza.AI
{
    /// <summary>
    /// Runs to the player and attacks as soon as it can. Comes in at its own angle, so a group surrounds the player.
    /// When the player gets away, or the way is blocked, it goes to search where the player was last seen.
    /// </summary>
    public sealed class ChaseState : IState
    {
        private const float RepathInterval = 0.15f;
        private const float FlankStartDistance = 4f;
        private const float MaxFlankOffset = 3f;
        private const float StuckSpeed = 0.2f;
        private const float StuckTime = 2.5f;
        private const float StuckIgnoreDistance = 5f;

        private readonly Enemy enemy;
        private float repathTimer;
        private float stuckTimer;

        public ChaseState(Enemy enemy)
        {
            this.enemy = enemy;
        }

        public void Enter()
        {
            repathTimer = 0f;
            stuckTimer = 0f;
            enemy.Agent.isStopped = false;
            enemy.Animator.PlayLocomotion();
            if (enemy.HasLivingTarget)
            {
                enemy.LastKnownTargetPosition = enemy.Target.transform.position;
            }
        }

        public void Tick()
        {
            if (!enemy.HasLivingTarget)
            {
                enemy.ChangeState(enemy.IdleState);
                return;
            }

            float distance = enemy.ToTarget.magnitude;
            if (!enemy.IsRelentless && distance > enemy.Data.LoseRange)
            {
                GiveUp();
                return;
            }

            enemy.LastKnownTargetPosition = enemy.Target.transform.position;

            if (enemy.TrySelectAttack())
            {
                enemy.ChangeState(enemy.AttackState);
                return;
            }

            if (IsStuck(distance))
            {
                GiveUp();
                return;
            }

            repathTimer -= Time.deltaTime;
            if (repathTimer <= 0f)
            {
                repathTimer = RepathInterval;
                enemy.Agent.SetDestination(GetApproachPoint(distance));
            }
        }

        public void Exit()
        {
            enemy.Agent.isStopped = true;
            enemy.Agent.velocity = Vector3.zero;
        }

        /// <summary>Bosses keep to their arena. Others go looking where the player was last seen.</summary>
        private void GiveUp()
        {
            if (enemy.Data.IsBoss || !enemy.Agent.isOnNavMesh)
            {
                enemy.ChangeState(enemy.IdleState);
                return;
            }

            enemy.Search(enemy.LastKnownTargetPosition);
        }

        /// <summary>
        /// A point a bit to the side of the player, so the enemy arrives from its own angle.
        /// The side step shrinks to nothing as it gets close.
        /// </summary>
        private Vector3 GetApproachPoint(float distance)
        {
            Vector3 player = enemy.Target.transform.position;
            if (distance <= FlankStartDistance)
            {
                return player;
            }

            Vector3 fromPlayer = -enemy.ToTarget / distance;
            float offset = Mathf.Min(MaxFlankOffset, (distance - FlankStartDistance) * 0.3f);
            Vector3 point = player + Quaternion.Euler(0f, enemy.FlankAngle, 0f) * fromPlayer * offset;
            return NavMesh.SamplePosition(point, out NavMeshHit hit, 1f, NavMesh.AllAreas) ? hit.position : player;
        }

        /// <summary>Has not moved for a while although the player is still out of reach.</summary>
        private bool IsStuck(float distance)
        {
            // Close to the player a crowd blocking the way is normal, so only count it farther out.
            bool isWaiting = enemy.Agent.pathPending || distance <= enemy.Data.AttackRange + StuckIgnoreDistance;
            if (isWaiting || enemy.Agent.velocity.sqrMagnitude > StuckSpeed * StuckSpeed)
            {
                stuckTimer = 0f;
                return false;
            }

            stuckTimer += Time.deltaTime;
            return stuckTimer >= StuckTime && !enemy.IsRelentless;
        }
    }
}
