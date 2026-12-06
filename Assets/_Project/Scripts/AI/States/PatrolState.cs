using UnityEngine;
using UnityEngine.AI;

namespace ProjectOaza.AI
{
    /// <summary>Shuffles slowly to a random spot near home, then rests in <see cref="IdleState"/> again.</summary>
    public sealed class PatrolState : IState
    {
        private const int Tries = 6;
        private const float SampleDistance = 2f;
        private const float ArriveDistance = 0.6f;
        private const float MaxWalkTime = 12f;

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
            walkTimer = MaxWalkTime;
            enemy.Animator.PlayLocomotion();
            if (enemy.Agent.isOnNavMesh && TryPickPoint(out Vector3 point))
            {
                enemy.Agent.isStopped = false;
                enemy.Agent.SetDestination(point);
            }
            else
            {
                walkTimer = 0f;
            }
        }

        public void Tick()
        {
            if (enemy.CanSeeTarget)
            {
                enemy.ChangeState(enemy.ChaseState);
                return;
            }

            walkTimer -= Time.deltaTime;
            bool hasArrived = !enemy.Agent.isOnNavMesh
                              || (!enemy.Agent.pathPending && enemy.Agent.remainingDistance <= ArriveDistance);
            if (hasArrived || walkTimer <= 0f)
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

        private bool TryPickPoint(out Vector3 point)
        {
            float radius = enemy.Data.PatrolRadius;
            for (int i = 0; i < Tries; i++)
            {
                Vector2 offset = Random.insideUnitCircle * radius;
                Vector3 candidate = enemy.Home + new Vector3(offset.x, 0f, offset.y);
                if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, SampleDistance, NavMesh.AllAreas))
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
