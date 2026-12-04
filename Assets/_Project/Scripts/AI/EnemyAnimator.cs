using ProjectOaza.Combat;
using UnityEngine;
using UnityEngine.AI;

namespace ProjectOaza.AI
{
    /// <summary>Plays enemy animations and matches their speed to the movement and attack timing.</summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class EnemyAnimator : MonoBehaviour
    {
        private const float BlendTime = 0.15f;
        private const float StaggerLeanAngle = -25f;
        private const float LeanSpeed = 250f;

        private static readonly int Locomotion = Animator.StringToHash("Locomotion");
        private static readonly int Attack = Animator.StringToHash("Attack");
        private static readonly int Roar = Animator.StringToHash("Roar");
        private static readonly int Charge = Animator.StringToHash("Charge");
        private static readonly int Death = Animator.StringToHash("Death");
        private static readonly int Moving = Animator.StringToHash("Moving");
        private static readonly int MoveRate = Animator.StringToHash("MoveRate");
        private static readonly int AttackRate = Animator.StringToHash("AttackRate");

        [SerializeField] private Animator animator;
        [Tooltip("Only for enemies holding a weapon.")]
        [SerializeField] private HandIK handIK;
        [Tooltip("Speed (m/s) at which the move animation looks right.")]
        [SerializeField, Min(0.1f)] private float moveClipSpeed = 2.56f;
        [Tooltip("Time in the attack animation when the hit lands.")]
        [SerializeField, Min(0.01f)] private float attackClipHitTime = 1.05f;

        private NavMeshAgent agent;
        private float leanAngle;
        private bool isStaggered;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
        }

        private void Update()
        {
            float speed = agent.enabled ? agent.velocity.magnitude : 0f;
            bool isMoving = speed > 0.1f;
            animator.SetFloat(Moving, isMoving ? 1f : 0f, 0.1f, Time.deltaTime);
            animator.SetFloat(MoveRate, isMoving ? speed / moveClipSpeed : 1f);

            leanAngle = Mathf.MoveTowards(leanAngle, isStaggered ? StaggerLeanAngle : 0f, LeanSpeed * Time.deltaTime);
            animator.transform.localRotation = Quaternion.Euler(leanAngle, 0f, 0f);
        }

        public void PlayLocomotion()
        {
            animator.CrossFadeInFixedTime(Locomotion, BlendTime);
        }

        public void PlayAttack(float windup)
        {
            animator.SetFloat(AttackRate, attackClipHitTime / windup);
            animator.CrossFadeInFixedTime(Attack, BlendTime, 0, 0f);
        }

        public void PlayRoar()
        {
            animator.CrossFadeInFixedTime(Roar, BlendTime, 0, 0f);
        }

        public void PlayCharge()
        {
            animator.CrossFadeInFixedTime(Charge, BlendTime);
        }

        public void PlayDeath()
        {
            if (handIK != null)
            {
                handIK.Release();
            }

            animator.CrossFadeInFixedTime(Death, BlendTime);
        }

        public void SetStaggered(bool value)
        {
            isStaggered = value;
        }
    }
}
