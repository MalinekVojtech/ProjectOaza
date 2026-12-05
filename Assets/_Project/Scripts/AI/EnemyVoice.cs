using ProjectOaza.Combat;
using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>Makes an enemy groan, roar when it notices the player, and cry out when hurt or killed.</summary>
    [RequireComponent(typeof(Enemy))]
    public sealed class EnemyVoice : MonoBehaviour
    {
        private const float MouthHeight = 1.5f;

        [Tooltip("Seconds between two pain sounds, so a machine gun does not make a choir.")]
        [SerializeField, Min(0f)] private float hurtInterval = 0.5f;

        private Enemy enemy;
        private EnemyVoiceData voice;
        private float groanTimer;
        private float nextHurtTime;
        private bool wasIdle = true;

        private Vector3 Mouth => transform.position + Vector3.up * MouthHeight;

        private void Awake()
        {
            enemy = GetComponent<Enemy>();
        }

        private void OnEnable()
        {
            enemy.StateChanged += OnStateChanged;
            enemy.Health.Damaged += OnDamaged;
            enemy.Health.Died += OnDied;
        }

        private void OnDisable()
        {
            enemy.StateChanged -= OnStateChanged;
            enemy.Health.Damaged -= OnDamaged;
            enemy.Health.Died -= OnDied;
        }

        private void Start()
        {
            voice = enemy.Data.Voice;
            if (voice != null)
            {
                // Spread out, so a group does not groan in chorus.
                groanTimer = Random.Range(0f, voice.GroanInterval.y);
            }
        }

        private void Update()
        {
            if (voice == null || enemy.Health.IsDead)
            {
                return;
            }

            groanTimer -= Time.deltaTime;
            if (groanTimer <= 0f)
            {
                groanTimer = Random.Range(voice.GroanInterval.x, voice.GroanInterval.y);
                GameAudio.Play(voice.Groan, Mouth);
            }
        }

        private void OnStateChanged(IState state)
        {
            if (voice == null)
            {
                return;
            }

            // Only when it first notices the player, not every time it goes back to chasing.
            if (state == enemy.ChaseState && wasIdle)
            {
                GameAudio.Play(voice.Alert, Mouth);
                groanTimer = Random.Range(voice.GroanInterval.x, voice.GroanInterval.y);
            }
            else if (state == enemy.AttackState)
            {
                GameAudio.Play(voice.Attack, Mouth);
            }

            wasIdle = state == enemy.IdleState;
        }

        private void OnDamaged(DamageInfo damage)
        {
            if (voice == null || enemy.Health.IsDead || Time.time < nextHurtTime)
            {
                return;
            }

            nextHurtTime = Time.time + hurtInterval;
            GameAudio.Play(voice.Hurt, Mouth);
        }

        private void OnDied()
        {
            if (voice != null)
            {
                GameAudio.Play(voice.Death, Mouth);
            }
        }
    }
}
