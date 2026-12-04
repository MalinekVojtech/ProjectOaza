using ProjectOaza.Combat;
using ProjectOaza.Core;
using UnityEngine;
using UnityEngine.AI;

namespace ProjectOaza.AI
{
    /// <summary>
    /// Connects the parts of an enemy and owns its state machine. Behavior lives in the states,
    /// differences between enemy types live in <see cref="EnemyData"/> and <see cref="EnemyAttack"/>.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent), typeof(HealthSystem), typeof(EnemyAnimator))]
    public sealed class Enemy : MonoBehaviour
    {
        private const string PlayerTag = "Player";
        private const float StaggerDecayPerSecond = 4f;
        private const float TurnSpeed = 360f;

        [SerializeField] private EnemyData data;

        private readonly StateMachine stateMachine = new StateMachine();
        private EnemyAttack[] attacks;
        private float staggerBuildup;

        public EnemyData Data => data;
        public NavMeshAgent Agent { get; private set; }
        public HealthSystem Health { get; private set; }
        public EnemyAnimator Animator { get; private set; }
        public HealthSystem Target { get; private set; }

        /// <summary>The attack chosen by <see cref="TrySelectAttack"/>.</summary>
        public EnemyAttack Attack { get; private set; }

        public IdleState IdleState { get; private set; }
        public ChaseState ChaseState { get; private set; }
        public AttackState AttackState { get; private set; }
        public StaggerState StaggerState { get; private set; }
        public DeadState DeadState { get; private set; }

        /// <summary>Damage adjusted by the difficulty.</summary>
        public float AttackDamage => ScaleDamage(data.AttackDamage);

        public bool IsStaggered => stateMachine.Current == StaggerState;
        public bool IsFighting => HasLivingTarget && !Health.IsDead && stateMachine.Current != IdleState;
        public bool HasLivingTarget => Target != null && !Target.IsDead;

        /// <summary>Horizontal offset from the enemy to the player.</summary>
        public Vector3 ToTarget
        {
            get
            {
                Vector3 offset = Target.transform.position - transform.position;
                offset.y = 0f;
                return offset;
            }
        }

        private void Awake()
        {
            Agent = GetComponent<NavMeshAgent>();
            Health = GetComponent<HealthSystem>();
            Animator = GetComponent<EnemyAnimator>();
            attacks = GetComponents<EnemyAttack>();

            IdleState = new IdleState(this);
            ChaseState = new ChaseState(this);
            AttackState = new AttackState(this);
            StaggerState = new StaggerState(this);
            DeadState = new DeadState(this);
        }

        private void OnEnable()
        {
            Health.Damaged += OnDamaged;
            Health.Died += OnDied;
        }

        private void OnDisable()
        {
            Health.Damaged -= OnDamaged;
            Health.Died -= OnDied;
        }

        private void Start()
        {
            GameObject player = GameObject.FindGameObjectWithTag(PlayerTag);
            Target = player != null ? player.GetComponent<HealthSystem>() : null;

            Health.SetMax(data.MaxHealth);
            Agent.speed = data.MoveSpeed * GameManager.Instance.Difficulty.EnemySpeedMultiplier;
            stateMachine.ChangeState(IdleState);
        }

        private void Update()
        {
            staggerBuildup = Mathf.Max(0f, staggerBuildup - StaggerDecayPerSecond * Time.deltaTime);
            stateMachine.Tick();
        }

        public void ChangeState(IState next)
        {
            if (stateMachine.Current != DeadState)
            {
                stateMachine.ChangeState(next);
            }
        }

        /// <summary>Picks the first attack that can be used now. Their order on the enemy is their priority.</summary>
        public bool TrySelectAttack()
        {
            foreach (EnemyAttack attack in attacks)
            {
                if (attack.CanReachTarget())
                {
                    Attack = attack;
                    return true;
                }
            }

            return false;
        }

        public float ScaleDamage(float damage)
        {
            return damage * GameManager.Instance.Difficulty.EnemyDamageMultiplier;
        }

        /// <summary>Wakes up an enemy that has not noticed the player yet.</summary>
        public void Alert()
        {
            if (stateMachine.Current == IdleState && HasLivingTarget)
            {
                ChangeState(ChaseState);
            }
        }

        public void FaceTarget()
        {
            Vector3 direction = ToTarget;
            if (direction.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation, Quaternion.LookRotation(direction), TurnSpeed * Time.deltaTime);
            }
        }

        private void OnDamaged(DamageInfo damage)
        {
            if (Health.IsDead || IsStaggered)
            {
                return;
            }

            staggerBuildup += damage.Knockback;
            if (staggerBuildup >= data.StaggerThreshold)
            {
                staggerBuildup = 0f;
                ChangeState(StaggerState);
            }
            else
            {
                Alert();
            }
        }

        private void OnDied()
        {
            ChangeState(DeadState);
        }
    }
}
