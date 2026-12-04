using UnityEngine;
using UnityEngine.AI;

namespace ProjectOaza.AI
{
    /// <summary>Runs straight ahead and hits the player on the way. Running into a wall stuns the boss.</summary>
    public sealed class ChargeAttack : TelegraphedAttack
    {
        private const float WallCheckDistance = 0.3f;

        private float remainingDistance;
        private bool hasHit;

        public override float Duration => base.Duration + Data.ChargeDistance / Data.ChargeSpeed;

        public override void BeginWindup()
        {
            Enemy.Animator.PlayRoar();
            Telegraph.Show(Data.Radius * 2f, Data.ChargeDistance, Windup);
        }

        public override void Execute()
        {
            Telegraph.Hide();
            Enemy.Animator.PlayCharge();
            remainingDistance = Data.ChargeDistance;
            hasHit = false;
        }

        public override void Continue()
        {
            if (remainingDistance <= 0f)
            {
                return;
            }

            float step = Mathf.Min(Data.ChargeSpeed * Time.deltaTime, remainingDistance);
            Vector3 wallCheck = transform.position + transform.forward * (step + WallCheckDistance);
            if (Enemy.Agent.Raycast(wallCheck, out NavMeshHit _))
            {
                Enemy.ChangeState(Enemy.StaggerState);
                return;
            }

            Enemy.Agent.Move(transform.forward * step);
            remainingDistance -= step;

            if (!hasHit && Enemy.ToTarget.magnitude <= Data.Radius)
            {
                hasHit = true;
                HitTarget();
            }

            if (remainingDistance <= 0f)
            {
                Enemy.Animator.PlayLocomotion();
            }
        }
    }
}
