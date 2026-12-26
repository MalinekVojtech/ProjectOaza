using ProjectOaza.Combat;
using UnityEngine;
using UnityEngine.AI;

namespace ProjectOaza.AI
{
    /// <summary>
    /// Plays enemy animations and matches their speed to the movement and attack timing.
    /// Slow movement uses the walk clip when there is one, faster movement the run clip.
    /// </summary>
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
        private static readonly int Feed = Animator.StringToHash("Feed");
        private static readonly int Moving = Animator.StringToHash("Moving");
        private static readonly int MoveRate = Animator.StringToHash("MoveRate");
        private static readonly int AttackRate = Animator.StringToHash("AttackRate");

        // Names of the clips in the base controller, also when an override controller swaps them.
        private const string FeedClip = "ZombieBiting";
        private const string RoarClip = "ZombieScream";
        private const float WalkBlend = 0.5f;
        private const float RunBlend = 1f;
        private const float MinWalkRate = 0.5f;
        private const float MaxWalkRate = 2.8f;

        /// <summary>Something a calm enemy does while it rests.</summary>
        public enum IdleAction
        {
            None,
            Feed,
            Groan,
        }

        [SerializeField] private Animator animator;
        [Tooltip("Only for enemies holding a weapon.")]
        [SerializeField] private HandIK handIK;
        [Tooltip("Speed (m/s) at which the move animation looks right.")]
        [SerializeField, Min(0.1f)] private float moveClipSpeed = 2.56f;
        [Tooltip("Speed (m/s) at which the walk animation looks right. 0 = the controller has no walk clip.")]
        [SerializeField, Min(0f)] private float walkClipSpeed;
        [Header("While resting")]
        [Tooltip("Kneels down and feeds. The controller needs a Feed state.")]
        [SerializeField] private bool canFeed;
        [Tooltip("Groans with the roar animation.")]
        [SerializeField] private bool canGroan;
        [Tooltip("Time in the attack animation when the hit lands.")]
        [SerializeField, Min(0.01f)] private float attackClipHitTime = 1.05f;

        private NavMeshAgent agent;
        private Renderer body;
        private float leanAngle;
        private bool isStaggered;
        private float feedLength;
        private float roarLength;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            body = animator.GetComponentInChildren<Renderer>();
            feedLength = GetClipLength(FeedClip);
            roarLength = GetClipLength(RoarClip);
        }

        private void Update()
        {
            // The animator does not move bones off screen anyway, so there is nothing to keep up to date.
            if (body != null && !body.isVisible && !isStaggered && Mathf.Approximately(leanAngle, 0f))
            {
                return;
            }

            float speed = agent.enabled ? agent.velocity.magnitude : 0f;
            bool isMoving = speed > 0.1f;
            bool isWalking = isMoving && walkClipSpeed > 0f && speed <= walkClipSpeed * MaxWalkRate;
            float blend = !isMoving ? 0f : isWalking ? WalkBlend : RunBlend;
            float rate = !isMoving ? 1f
                : isWalking ? Mathf.Max(MinWalkRate, speed / walkClipSpeed)
                : speed / moveClipSpeed;
            animator.SetFloat(Moving, blend, 0.1f, Time.deltaTime);
            animator.SetFloat(MoveRate, rate);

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

        /// <summary>A random action this enemy can do while resting, or None.</summary>
        public IdleAction PickIdleAction()
        {
            bool feeds = canFeed && feedLength > 0f;
            bool groans = canGroan && roarLength > 0f;
            if (feeds && groans)
            {
                // Feeding is the usual pastime, groaning the exception.
                return Random.value < 0.7f ? IdleAction.Feed : IdleAction.Groan;
            }

            return feeds ? IdleAction.Feed : groans ? IdleAction.Groan : IdleAction.None;
        }

        /// <summary>Plays the action and returns how long it lasts. 0 when it was not played.</summary>
        public float PlayIdleAction(IdleAction action)
        {
            switch (action)
            {
                case IdleAction.Feed:
                    animator.CrossFadeInFixedTime(Feed, BlendTime, 0, 0f);
                    return feedLength;
                case IdleAction.Groan:
                    PlayRoar();
                    return roarLength;
                default:
                    return 0f;
            }
        }

        /// <summary>Length of a clip of the base controller, or of the clip an override controller puts there.</summary>
        private float GetClipLength(string clipName)
        {
            RuntimeAnimatorController controller = animator.runtimeAnimatorController;
            if (controller == null)
            {
                return 0f;
            }

            if (controller is AnimatorOverrideController overrides)
            {
                AnimationClip swapped = overrides[clipName];
                return swapped != null ? swapped.length : 0f;
            }

            foreach (AnimationClip clip in controller.animationClips)
            {
                if (clip.name == clipName)
                {
                    return clip.length;
                }
            }

            return 0f;
        }
    }
}
