using System;
using System.Collections.Generic;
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
        private const float TargetSearchInterval = 0.5f;

        [SerializeField] private EnemyData data;

        private static readonly List<Enemy> active = new List<Enemy>();

        private readonly StateMachine stateMachine = new StateMachine();
        private EnemyAttack[] attacks;
        private float staggerBuildup;
        private bool isHuntingOnStart;
        private HealthSystem target;
        private float nextTargetSearch;

        /// <summary>Never gives up the chase, however far the player runs. Used in the arena.</summary>
        public bool IsRelentless { get; set; }

        /// <summary>Any enemy was hit: the enemy, the hit and how much health it really lost.</summary>
        public static event Action<Enemy, DamageInfo, float> AnyDamaged;

        /// <summary>Every enemy currently in the scene.</summary>
        public static IReadOnlyList<Enemy> Active => active;

        /// <summary>The state the enemy has just changed to.</summary>
        public event Action<IState> StateChanged;

        public EnemyData Data => data;
        public NavMeshAgent Agent { get; private set; }
        public HealthSystem Health { get; private set; }
        public EnemyAnimator Animator { get; private set; }

        /// <summary>
        /// The player. Searched again until found: the player is hidden during the new game intro,
        /// exactly when enemies from spawners look for them for the first time.
        /// </summary>
        public HealthSystem Target
        {
            get
            {
                if (target == null && Time.time >= nextTargetSearch)
                {
                    nextTargetSearch = Time.time + TargetSearchInterval;
                    GameObject player = GameObject.FindGameObjectWithTag(PlayerTag);
                    target = player != null ? player.GetComponent<HealthSystem>() : null;
                }

                return target;
            }
        }

        /// <summary>The attack chosen by <see cref="TrySelectAttack"/>.</summary>
        public EnemyAttack Attack { get; private set; }

        public IdleState IdleState { get; private set; }
        public PatrolState PatrolState { get; private set; }
        public ChaseState ChaseState { get; private set; }
        public AttackState AttackState { get; private set; }
        public StaggerState StaggerState { get; private set; }
        public DeadState DeadState { get; private set; }

        /// <summary>Extra damage on top of the difficulty, for example for elites.</summary>
        public float DamageMultiplier { get; set; } = 1f;

        /// <summary>Damage adjusted by the difficulty.</summary>
        public float AttackDamage => ScaleDamage(data.AttackDamage);

        public bool IsStaggered => stateMachine.Current == StaggerState;
        public bool IsFighting => HasLivingTarget && !Health.IsDead && !IsCalm;

        /// <summary>Has not noticed the player: standing around or on patrol.</summary>
        public bool IsCalm => stateMachine.Current == IdleState || stateMachine.Current == PatrolState;

        /// <summary>The player is alive and close enough to be noticed.</summary>
        public bool CanSeeTarget => HasLivingTarget && ToTarget.magnitude <= data.DetectionRange;

        /// <summary>Where the enemy stood when the scene started. Patrols stay around it.</summary>
        public Vector3 Home { get; private set; }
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
            PatrolState = new PatrolState(this);
            ChaseState = new ChaseState(this);
            AttackState = new AttackState(this);
            StaggerState = new StaggerState(this);
            DeadState = new DeadState(this);
        }

        private void OnEnable()
        {
            Health.Damaged += OnDamaged;
            Health.Died += OnDied;
            GameNoise.Made += OnNoise;
            active.Add(this);
        }

        private void OnDisable()
        {
            Health.Damaged -= OnDamaged;
            Health.Died -= OnDied;
            GameNoise.Made -= OnNoise;
            active.Remove(this);
        }

        private void Start()
        {
            Home = transform.position;
            Health.SetMax(data.MaxHealth);
            Agent.speed = data.MoveSpeed * GameManager.Instance.Difficulty.EnemySpeedMultiplier;
            stateMachine.ChangeState(IdleState);
            if (isHuntingOnStart)
            {
                Alert();
            }
        }

        /// <summary>The enemy goes after the player right away, even from far away. Call before Start.</summary>
        public void HuntOnStart()
        {
            isHuntingOnStart = true;
        }

        private void Update()
        {
            staggerBuildup = Mathf.Max(0f, staggerBuildup - StaggerDecayPerSecond * Time.deltaTime);
            stateMachine.Tick();
        }

        public void ChangeState(IState next)
        {
            if (next == ChaseState || next == AttackState)
            {
                Bestiary.MarkSeen(data.name);
            }

            if (stateMachine.Current != DeadState)
            {
                stateMachine.ChangeState(next);
                StateChanged?.Invoke(next);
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
            return damage * GameManager.Instance.Difficulty.EnemyDamageMultiplier * DamageMultiplier;
        }

        /// <summary>Wakes up an enemy that has not noticed the player yet.</summary>
        public void Alert()
        {
            if (IsCalm && HasLivingTarget)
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
            AnyDamaged?.Invoke(this, damage, Health.LastDamageAmount);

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

        private void OnNoise(Vector3 position, float radius)
        {
            if ((position - transform.position).sqrMagnitude <= radius * radius)
            {
                Alert();
            }
        }

        private void OnDied()
        {
            GameManager.Instance.RecordKill();
            Bestiary.AddKill(data.name);
            ChangeState(DeadState);
        }
    }
}
