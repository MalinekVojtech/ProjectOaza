using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>Balance values of one enemy type.</summary>
    [CreateAssetMenu(fileName = "Enemy", menuName = "Project Oaza/Enemy")]
    public sealed class EnemyData : ScriptableObject
    {
        [Header("Journal")]
        [SerializeField] private string displayName = "Walker";
        [SerializeField] private Sprite portrait;
        [SerializeField, TextArea(2, 6)] private string description;
        [Tooltip("How to beat it.")]
        [SerializeField, TextArea(2, 4)] private string tip;
        [SerializeField] private bool isBoss;

        [Header("Sound")]
        [Tooltip("Groans, roars and screams. Enemies of a kind can share one.")]
        [SerializeField] private EnemyVoiceData voice;

        [Header("Body")]
        [SerializeField, Min(1f)] private float maxHealth = 60f;
        [SerializeField, Min(0f)] private float moveSpeed = 2f;
        [Tooltip("How long the body stays after death. 0 = disappears immediately.")]
        [SerializeField, Min(0f)] private float corpseDuration = 8f;

        [Header("Senses")]
        [SerializeField, Min(0f)] private float detectionRange = 14f;
        [SerializeField, Min(0f)] private float loseRange = 35f;

        [Header("Patrol")]
        [Tooltip("How far from its spawn point the enemy wanders while it has not noticed the player. 0 = stands still.")]
        [SerializeField, Min(0f)] private float patrolRadius = 7f;
        [Tooltip("Walking speed on patrol, as a part of the normal speed.")]
        [SerializeField, Range(0.1f, 1f)] private float patrolSpeedMultiplier = 0.4f;
        [Tooltip("Seconds it stands still between two walks (random between x and y).")]
        [SerializeField] private Vector2 patrolRest = new Vector2(2f, 6f);
        [Tooltip("Chance to walk on to the next patrol point right away instead of resting.")]
        [SerializeField, Range(0f, 1f)] private float patrolChainChance = 0.5f;
        [Tooltip("Chance that a rest is spent doing something, such as feeding or groaning.")]
        [SerializeField, Range(0f, 1f)] private float idleActionChance = 0.4f;

        [Header("Search")]
        [Tooltip("Seconds it searches the place where it lost the player or heard a noise (random between x and y).")]
        [SerializeField] private Vector2 searchDuration = new Vector2(10f, 16f);
        [Tooltip("How far from that place it looks around.")]
        [SerializeField, Min(0f)] private float searchRadius = 7f;
        [Tooltip("Walking speed while searching, as a part of the normal speed.")]
        [SerializeField, Range(0.1f, 1f)] private float searchSpeedMultiplier = 0.6f;
        [Tooltip("Noise this many times farther than its loud radius makes the enemy come and look.")]
        [SerializeField, Min(1f)] private float noiseInvestigateMultiplier = 1.75f;
        [Tooltip("Calm allies this close join in when the enemy notices the player. 0 = none.")]
        [SerializeField, Min(0f)] private float allyAlertRadius = 9f;

        [Header("Attack")]
        [SerializeField, Min(0f)] private float attackRange = 1.6f;
        [SerializeField, Min(0f)] private float attackDamage = 10f;
        [SerializeField, Min(0f)] private float attackKnockback = 3f;
        [Tooltip("Warning time before the attack lands. The player can dodge during it.")]
        [SerializeField, Min(0.05f)] private float attackWindup = 0.6f;
        [Tooltip("Length of the whole attack including the windup and the rest after it.")]
        [SerializeField, Min(0.1f)] private float attackDuration = 1.4f;

        [Header("Stagger")]
        [Tooltip("Knockback needed in a short time to interrupt the enemy.")]
        [SerializeField, Min(0f)] private float staggerThreshold = 6f;
        [SerializeField, Min(0f)] private float staggerDuration = 0.6f;
        [Tooltip("1 = full knockback, 0 = cannot be pushed.")]
        [SerializeField, Range(0f, 1f)] private float pushMultiplier = 1f;

        [Header("Only some enemy types")]
        [SerializeField, Min(0f)] private float projectileSpeed = 14f;
        [SerializeField, Min(0f)] private float explosionRadius = 3.5f;
        [Tooltip("Damage taken from the front when armored. 0.25 = a quarter.")]
        [SerializeField, Range(0f, 1f)] private float frontalDamageMultiplier = 0.25f;

        public string DisplayName => displayName;
        public Sprite Portrait => portrait;
        public string Description => description;
        public string Tip => tip;
        public bool IsBoss => isBoss;
        public float MaxHealth => maxHealth;
        public float MoveSpeed => moveSpeed;
        public float CorpseDuration => corpseDuration;
        public float DetectionRange => detectionRange;
        public float LoseRange => loseRange;
        public float PatrolRadius => patrolRadius;
        public float PatrolSpeedMultiplier => patrolSpeedMultiplier;
        public Vector2 PatrolRest => patrolRest;
        public float PatrolChainChance => patrolChainChance;
        public float IdleActionChance => idleActionChance;
        public Vector2 SearchDuration => searchDuration;
        public float SearchRadius => searchRadius;
        public float SearchSpeedMultiplier => searchSpeedMultiplier;
        public float NoiseInvestigateMultiplier => noiseInvestigateMultiplier;
        public float AllyAlertRadius => allyAlertRadius;
        public float AttackRange => attackRange;
        public float AttackDamage => attackDamage;
        public float AttackKnockback => attackKnockback;
        public float AttackWindup => attackWindup;
        public float AttackDuration => attackDuration;
        public float StaggerThreshold => staggerThreshold;
        public float StaggerDuration => staggerDuration;
        public float PushMultiplier => pushMultiplier;
        public float ProjectileSpeed => projectileSpeed;
        public float ExplosionRadius => explosionRadius;
        public float FrontalDamageMultiplier => frontalDamageMultiplier;
        public EnemyVoiceData Voice => voice;
    }
}
