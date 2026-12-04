using System;
using ProjectOaza.Combat;
using UnityEngine;

namespace ProjectOaza.Player
{
    /// <summary>
    /// Grenade key takes out a grenade and shows where it will land, attack throws it, grenade key again puts it away.
    /// Weapons are put away in the meantime.
    /// </summary>
    [RequireComponent(typeof(PlayerInputReader), typeof(PlayerAim), typeof(PlayerWeapons))]
    public sealed class PlayerGrenades : MonoBehaviour
    {
        private const float ThrowDuration = 0.25f;

        [SerializeField] private GrenadeData data;
        [SerializeField] private Grenade grenadePrefab;
        [SerializeField] private ThrowPreview preview;
        [SerializeField] private GameObject weaponSocket;

        [Header("Hand")]
        [SerializeField] private Transform hand;
        [SerializeField] private GameObject handModel;
        [Tooltip("Where the hand ends after the throw, relative to the player.")]
        [SerializeField] private Vector3 throwEndPosition = new Vector3(0.2f, 1.3f, 0.6f);

        private PlayerInputReader input;
        private PlayerAim aim;
        private PlayerWeapons weapons;
        private Vector3 readyPosition;
        private float throwTimer;
        private bool isAiming;
        private bool isThrowing;

        public event Action<int> CountChanged;

        /// <summary>True when the hand takes a grenade, false when it returns to the weapon.</summary>
        public event Action<bool> HeldChanged;

        public int Count { get; private set; }
        public int MaxCount => data.MaxCount;
        public Transform Hand => hand;

        private void Awake()
        {
            input = GetComponent<PlayerInputReader>();
            aim = GetComponent<PlayerAim>();
            weapons = GetComponent<PlayerWeapons>();
            readyPosition = hand.localPosition;
            handModel.SetActive(false);
            Count = data.StartCount;
        }

        private void OnEnable()
        {
            input.GrenadePressed += ToggleAim;
            weapons.WeaponChanged += OnWeaponChanged;
        }

        private void OnDisable()
        {
            // Happens on death, so the weapons stay put away.
            input.GrenadePressed -= ToggleAim;
            weapons.WeaponChanged -= OnWeaponChanged;
            preview.Hide();
            handModel.SetActive(false);
        }

        private void Update()
        {
            if (isThrowing)
            {
                UpdateThrow();
            }
            else if (isAiming)
            {
                UpdateAim();
            }
        }

        public void SetCount(int value)
        {
            Count = Mathf.Clamp(value, 0, MaxCount);
            CountChanged?.Invoke(Count);
        }

        private void ToggleAim()
        {
            if (isThrowing || Time.timeScale <= 0f)
            {
                return;
            }

            if (isAiming)
            {
                PutAway();
            }
            else if (Count > 0)
            {
                TakeOut();
            }
        }

        private void TakeOut()
        {
            isAiming = true;
            hand.localPosition = readyPosition;
            handModel.SetActive(true);
            weapons.enabled = false;
            weaponSocket.SetActive(false);
            HeldChanged?.Invoke(true);
        }

        private void PutAway()
        {
            isAiming = false;
            isThrowing = false;
            handModel.SetActive(false);
            preview.Hide();
            weapons.enabled = true;
            weaponSocket.SetActive(true);
            HeldChanged?.Invoke(false);
        }

        private void UpdateAim()
        {
            Vector3 offset = Vector3.ClampMagnitude(aim.GetGroundPoint(data.MaxRange) - transform.position, data.MaxRange);
            Vector3 velocity = data.GetThrowVelocity(aim.AimOrigin, transform.position + offset);
            preview.Show(aim.AimOrigin, velocity, data.Radius, transform.position);

            if (input.WasAttackPressed)
            {
                Throw(velocity);
            }
        }

        private void Throw(Vector3 velocity)
        {
            // Starts inside the player, not at the hand, so it cannot be thrown through a wall.
            Grenade grenade = Instantiate(grenadePrefab, aim.AimOrigin, transform.rotation);
            grenade.Launch(data, velocity);
            SetCount(Count - 1);

            isThrowing = true;
            throwTimer = ThrowDuration;
            handModel.SetActive(false);
            preview.Hide();
        }

        private void UpdateThrow()
        {
            throwTimer -= Time.deltaTime;
            hand.localPosition = Vector3.Lerp(throwEndPosition, readyPosition, throwTimer / ThrowDuration);

            // Waiting for the button prevents an automatic weapon from firing right after the throw.
            if (throwTimer <= 0f && !input.IsAttackHeld)
            {
                PutAway();
            }
        }

        private void OnWeaponChanged(Weapon weapon)
        {
            if (isAiming)
            {
                PutAway();
            }
        }
    }
}
