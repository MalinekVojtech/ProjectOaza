using ProjectOaza.Combat;
using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.Player
{
    /// <summary>Jack's own sounds: steps, dash, pain, healing, switching weapons and throwing.</summary>
    [RequireComponent(typeof(PlayerMovement), typeof(HealthSystem), typeof(PlayerDash))]
    [RequireComponent(typeof(PlayerWeapons), typeof(PlayerGrenades), typeof(PlayerMedkits))]
    public sealed class PlayerSounds : MonoBehaviour
    {
        [Header("Steps")]
        [SerializeField] private SoundData footstep;
        [Tooltip("Meters walked between two steps at full speed.")]
        [SerializeField, Min(0.1f)] private float stepLength = 1.7f;

        [Header("Body")]
        [SerializeField] private SoundData dash;
        [SerializeField] private SoundData hurt;
        [SerializeField] private SoundData death;
        [SerializeField] private SoundData heal;
        [Tooltip("Seconds between two pain sounds.")]
        [SerializeField, Min(0f)] private float hurtInterval = 0.35f;

        [Header("Hands")]
        [Tooltip("Taking out a grenade or a molotov.")]
        [SerializeField] private SoundData takeOutThrowable;
        [SerializeField] private SoundData throwSound;

        private PlayerMovement movement;
        private HealthSystem health;
        private PlayerDash playerDash;
        private PlayerWeapons weapons;
        private PlayerGrenades grenades;
        private PlayerMedkits medkits;
        private float walked;
        private float nextHurtTime;
        private bool isReady;

        private void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            health = GetComponent<HealthSystem>();
            playerDash = GetComponent<PlayerDash>();
            weapons = GetComponent<PlayerWeapons>();
            grenades = GetComponent<PlayerGrenades>();
            medkits = GetComponent<PlayerMedkits>();
        }

        private void OnEnable()
        {
            playerDash.Dashed += OnDashed;
            health.Damaged += OnDamaged;
            health.Died += OnDied;
            medkits.Used += OnHealed;
            weapons.WeaponChanged += OnWeaponChanged;
            grenades.HeldChanged += OnThrowableHeld;
            grenades.Thrown += OnThrown;
        }

        private void OnDisable()
        {
            playerDash.Dashed -= OnDashed;
            health.Damaged -= OnDamaged;
            health.Died -= OnDied;
            medkits.Used -= OnHealed;
            weapons.WeaponChanged -= OnWeaponChanged;
            grenades.HeldChanged -= OnThrowableHeld;
            grenades.Thrown -= OnThrown;
        }

        private void Start()
        {
            // The weapon taken at the start of a scene should not make a sound.
            isReady = true;
        }

        private void Update()
        {
            if (playerDash.IsDashing || health.IsDead)
            {
                return;
            }

            Vector3 velocity = movement.NormalizedVelocity;
            float speed = velocity.magnitude;
            if (speed < 0.2f)
            {
                walked = stepLength * 0.6f;
                return;
            }

            walked += speed * Time.deltaTime * 6f;
            if (walked >= stepLength)
            {
                walked = 0f;
                SoundData step = GameAudio.Footsteps != null ? GameAudio.Footsteps : footstep;
                GameAudio.Play(step, transform.position, Mathf.Lerp(0.5f, 1f, speed));
            }
        }

        private void OnDashed(Vector3 direction)
        {
            GameAudio.Play(dash, transform.position);
        }

        private void OnDamaged(DamageInfo damage)
        {
            if (health.IsDead || Time.time < nextHurtTime || health.LastDamageAmount <= 0f)
            {
                return;
            }

            nextHurtTime = Time.time + hurtInterval;
            GameAudio.Play(hurt, transform.position);
        }

        private void OnDied()
        {
            GameAudio.Play(death, transform.position);
        }

        private void OnHealed()
        {
            GameAudio.Play(heal, transform.position);
        }

        private void OnWeaponChanged(Weapon weapon)
        {
            if (isReady)
            {
                GameAudio.Play(weapon.Data.EquipSound, transform.position);
            }
        }

        private void OnThrowableHeld(bool isHeld)
        {
            if (isHeld)
            {
                GameAudio.Play(takeOutThrowable, transform.position);
            }
        }

        private void OnThrown(GrenadeData data)
        {
            GameAudio.Play(throwSound, transform.position);
        }
    }
}
