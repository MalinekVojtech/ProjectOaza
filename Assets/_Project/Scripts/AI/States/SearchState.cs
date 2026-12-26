using UnityEngine;
using UnityEngine.AI;

namespace ProjectOaza.AI
{
    /// <summary>
    /// Goes to a place where the player was lost or a noise came from, then looks around it:
    /// stops, turns, walks to another spot nearby. When nothing turns up it stays and patrols there.
    /// </summary>
    public sealed class SearchState : IState
    {
        private const int Tries = 6;
        private const float SampleDistance = 2f;
        private const float ArriveDistance = 0.8f;
        private const float MaxWalkTime = 15f;
        private const float SenseMultiplier = 1.25f;
        private const float TurnSpeed = 120f;
        private static readonly Vector2 LookTime = new Vector2(1.2f, 2.8f);

        private readonly Enemy enemy;
        private Vector3 center;
        private float normalSpeed;
        private float searchTimer;
        private float walkTimer;
        private float lookTimer;
        private Quaternion lookRotation;
        private bool isLooking;

        public SearchState(Enemy enemy)
        {
            this.enemy = enemy;
        }

        /// <summary>The place to search. Set before changing to this state.</summary>
        public void SetPoint(Vector3 point)
        {
            center = point;
        }

        public void Enter()
        {
            Vector2 duration = enemy.Data.SearchDuration;
            searchTimer = Random.Range(duration.x, duration.y);
            normalSpeed = enemy.Agent.speed;
            enemy.Agent.speed = normalSpeed * enemy.Data.SearchSpeedMultiplier;
            enemy.SenseMultiplier = SenseMultiplier;
            enemy.Animator.PlayLocomotion();
            WalkTo(center);
        }

        public void Tick()
        {
            if (enemy.CanSeeTarget)
            {
                enemy.Notice();
                return;
            }

            searchTimer -= Time.deltaTime;
            if (searchTimer <= 0f)
            {
                // Nothing here: this is its area now.
                enemy.Home = center;
                enemy.ChangeState(enemy.IdleState);
                return;
            }

            if (isLooking)
            {
                lookTimer -= Time.deltaTime;
                enemy.transform.rotation = Quaternion.RotateTowards(
                    enemy.transform.rotation, lookRotation, TurnSpeed * Time.deltaTime);
                if (lookTimer <= 0f)
                {
                    WalkTo(PickSpotNear(center));
                }

                return;
            }

            walkTimer -= Time.deltaTime;
            bool hasArrived = !enemy.Agent.isOnNavMesh
                              || (!enemy.Agent.pathPending && enemy.Agent.remainingDistance <= ArriveDistance);
            if (hasArrived || walkTimer <= 0f)
            {
                LookAround();
            }
        }

        public void Exit()
        {
            enemy.Agent.speed = normalSpeed;
            enemy.SenseMultiplier = 1f;
            if (enemy.Agent.isOnNavMesh)
            {
                enemy.Agent.isStopped = true;
                enemy.Agent.velocity = Vector3.zero;
            }
        }

        private void WalkTo(Vector3 point)
        {
            isLooking = false;
            walkTimer = MaxWalkTime;
            if (enemy.Agent.isOnNavMesh)
            {
                enemy.Agent.isStopped = false;
                enemy.Agent.SetDestination(point);
            }
            else
            {
                walkTimer = 0f;
            }
        }

        private void LookAround()
        {
            isLooking = true;
            lookTimer = Random.Range(LookTime.x, LookTime.y);
            lookRotation = Quaternion.Euler(0f, enemy.transform.eulerAngles.y + Random.Range(-150f, 150f), 0f);
            if (enemy.Agent.isOnNavMesh)
            {
                enemy.Agent.isStopped = true;
                enemy.Agent.velocity = Vector3.zero;
            }
        }

        private Vector3 PickSpotNear(Vector3 point)
        {
            float radius = enemy.Data.SearchRadius;
            for (int i = 0; i < Tries; i++)
            {
                Vector2 offset = Random.insideUnitCircle * radius;
                Vector3 candidate = point + new Vector3(offset.x, 0f, offset.y);
                if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, SampleDistance, NavMesh.AllAreas))
                {
                    return hit.position;
                }
            }

            return point;
        }
    }
}
