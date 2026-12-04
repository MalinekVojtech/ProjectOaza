using ProjectOaza.Combat;
using UnityEngine;

namespace ProjectOaza.Player
{
    /// <summary>Moves the legs in the walking direction and puts the hands on the current weapon.</summary>
    [RequireComponent(typeof(PlayerMovement), typeof(PlayerWeapons), typeof(HealthSystem))]
    [RequireComponent(typeof(PlayerGrenades))]
    public sealed class PlayerAnimator : MonoBehaviour
    {
        private const float DampTime = 0.08f;

        private static readonly int MoveX = Animator.StringToHash("MoveX");
        private static readonly int MoveZ = Animator.StringToHash("MoveZ");
        private static readonly int Death = Animator.StringToHash("Death");

        [SerializeField] private Animator animator;
        [SerializeField] private HandIK handIK;

        private PlayerMovement movement;
        private PlayerWeapons weapons;
        private PlayerGrenades grenades;
        private HealthSystem health;

        private void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            weapons = GetComponent<PlayerWeapons>();
            grenades = GetComponent<PlayerGrenades>();
            health = GetComponent<HealthSystem>();
        }

        private void OnEnable()
        {
            weapons.WeaponChanged += HoldWeapon;
            grenades.HeldChanged += OnGrenadeHeldChanged;
            health.Died += OnDied;
        }

        private void OnDisable()
        {
            weapons.WeaponChanged -= HoldWeapon;
            grenades.HeldChanged -= OnGrenadeHeldChanged;
            health.Died -= OnDied;
        }

        private void Start()
        {
            HoldWeapon(weapons.Current);
        }

        private void Update()
        {
            Vector3 local = transform.InverseTransformDirection(movement.NormalizedVelocity);
            animator.SetFloat(MoveX, local.x, DampTime, Time.deltaTime);
            animator.SetFloat(MoveZ, local.z, DampTime, Time.deltaTime);
        }

        private void HoldWeapon(Weapon weapon)
        {
            handIK.SetGrips(weapon.RightHandGrip, weapon.LeftHandGrip);
        }

        private void OnGrenadeHeldChanged(bool isHeld)
        {
            if (isHeld)
            {
                handIK.SetGrips(grenades.Hand, null);
            }
            else
            {
                HoldWeapon(weapons.Current);
            }
        }

        private void OnDied()
        {
            handIK.Release();
            animator.CrossFadeInFixedTime(Death, 0.15f);
        }
    }
}
