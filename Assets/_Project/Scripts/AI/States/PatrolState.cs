using UnityEngine;
using UnityEngine.AI;

namespace ProjectOaza.AI
{
    /// <summary>
    /// Shuffles slowly from spot to spot around home. Often walks on to the next spot right away,
    /// otherwise rests in <see cref="IdleState"/> again.
    /// </summary>
    public sealed class PatrolState : IState
    {
        private const int Tries = 8;
        private const float SampleDistance = 2f;
        private const float ArriveDistance = 0.6f;
        private const float MaxWalkTime = 14f;
        private const float MinStep = 0.35f;

        private readonly Enemy enemy;
        private float normalSpeed;
        private float walkTimer;

        public PatrolState(Enemy enemy)
        {
            this.enemy = enemy;
        }

        public void Enter()
        {
            normalSpeed = enemy.Agent.speed;
            enemy.Agent.speed = normalSpeed * enemy.Data.PatrolSpeedMultiplier;
            enemy.Animator.PlayLocomotion();
            if (!TryWalkToNextSpot())
            {
                walkTimer = 0f;
            }
        }

        public void Tick()
        {
            if (enemy.CanSeeTarget)
            {
                enemy.Notice();
                return;
            }

            walkTimer -= Time.deltaTime;
            bool hasArrived = !enemy.Agent.isOnNavMesh
                              || (!enemy.Agent.pathPending && enemy.Agent.remainingDistance <= ArriveDistance);
            if (!hasArrived && walkTimer > 0f)
            {
                return;
            }

            bool walksOn = hasArrived && Random.value < enemy.Data.PatrolChainChance;
            if (!walksOn || !TryWalkToNextSpot())
            {
                enemy.ChangeState(enemy.IdleState);
            }
        }

        public void Exit()
        {
            enemy.Agent.speed = normalSpeed;
            if (!enemy.Agent.isOnNavMesh)
            {
                return;
            }

            enemy.Agent.isStopped = true;
            enemy.Agent.velocity = Vector3.zero;
        }

        private bool TryWalkToNextSpot()
        {
            walkTimer = MaxWalkTime;
            if (!enemy.Agent.isOnNavMesh || !TryPickPoint(out Vector3 point))
            {
                return false;
            }

            enemy.Agent.isStopped = false;
            enemy.Agent.SetDestination(point);
            return true;
        }

        /// <summary>A spot around home, not right next to where the enemy already stands.</summary>
        private bool TryPickPoint(out Vector3 point)
        {
            float radius = enemy.Data.PatrolRadius;
            float minStepSqr = radius * MinStep * radius * MinStep;
            for (int i = 0; i < Tries; i++)
            {
                Vector2 offset = Random.insideUnitCircle * radius;
                Vector3 candidate = enemy.Home + new Vector3(offset.x, 0f, offset.y);
                if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, SampleDistance, NavMesh.AllAreas)
                    && (hit.position - enemy.transform.position).sqrMagnitude >= minStepSqr)
                {
                    point = hit.position;
                    return true;
                }
            }

            point = enemy.transform.position;
            return false;
        }
    }
}
