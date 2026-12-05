using System;
using ProjectOaza.Combat;
using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.Player
{
    /// <summary>
    /// Throwables: a grenade on one key, a molotov on another. The key takes the throwable out and shows where it
    /// will land, attack throws it, the same key again puts it away. Weapons are put away in the meantime.
    /// </summary>
    [RequireComponent(typeof(PlayerInputReader), typeof(PlayerAim), typeof(PlayerWeapons))]
    public sealed class PlayerGrenades : MonoBehaviour
    {
        private const float ThrowDuration = 0.25f;

        [Tooltip("The first one is thrown with the grenade key, the second one with the molotov key.")]
        [SerializeField] private Throwable[] throwables;
        [SerializeField] private ThrowPreview preview;
        [SerializeField] private GameObject weaponSocket;

        [Header("Hand")]
        [SerializeField] private Transform hand;
        [Tooltip("Where the hand ends after the throw, relative to the player.")]
        [SerializeField] private Vector3 throwEndPosition = new Vector3(0.2f, 1.3f, 0.6f);

        private PlayerInputReader input;
        private PlayerAim aim;
        private PlayerWeapons weapons;
        private Throwable held;
        private Vector3 readyPosition;
        private float throwTimer;
        private bool isThrowing;

        /// <summary>Which throwable changed and how many the player has now.</summary>
        public event Action<GrenadeData, int> CountChanged;

        /// <summary>True when the hand takes a throwable, false when it returns to the weapon.</summary>
        public event Action<bool> HeldChanged;

        /// <summary>A throwable has just left the hand.</summary>
        public event Action<GrenadeData> Thrown;

        public Transform Hand => hand;

        private void Awake()
        {
            input = GetComponent<PlayerInputReader>();
            aim = GetComponent<PlayerAim>();
            weapons = GetComponent<PlayerWeapons>();
            readyPosition = hand.localPosition;
            foreach (Throwable throwable in throwables)
            {
                throwable.HandModel.SetActive(false);
                throwable.Count = throwable.Data.StartCount;
            }
        }

        private void OnEnable()
        {
            input.GrenadePressed += OnGrenadePressed;
            input.MolotovPressed += OnMolotovPressed;
            weapons.WeaponChanged += OnWeaponChanged;
        }

        private void OnDisable()
        {
            // Happens on death, so the weapons stay put away.
            input.GrenadePressed -= OnGrenadePressed;
            input.MolotovPressed -= OnMolotovPressed;
            weapons.WeaponChanged -= OnWeaponChanged;
            preview.Hide();
            held?.HandModel.SetActive(false);
        }

        private void Update()
        {
            if (isThrowing)
            {
                UpdateThrow();
            }
            else if (held != null)
            {
                UpdateAim();
            }
        }

        /// <summary>The throwable on the given key: 0 is the grenade, 1 the molotov.</summary>
        public GrenadeData GetData(int index)
        {
            return throwables[index].Data;
        }

        public int GetCount(GrenadeData data)
        {
            return Find(data).Count;
        }

        public int GetMaxCount(GrenadeData data)
        {
            return data.MaxCount + Find(data).Bonus;
        }

        public bool CanAdd(GrenadeData data)
        {
            return GetCount(data) < GetMaxCount(data);
        }

        public void SetCount(GrenadeData data, int value)
        {
            Throwable throwable = Find(data);
            throwable.Count = Mathf.Clamp(value, 0, GetMaxCount(data));
            if (throwable.Count > 0)
            {
                Codex.Unlock(Codex.Weapons, data.name);
            }

            CountChanged?.Invoke(data, throwable.Count);
        }

        /// <summary>Extra slots bought in the shop, from 0 to the throwable's maximum bonus.</summary>
        public int GetBonus(GrenadeData data)
        {
            return Find(data).Bonus;
        }

        public void SetBonus(GrenadeData data, int value)
        {
            Throwable throwable = Find(data);
            throwable.Bonus = Mathf.Clamp(value, 0, data.MaxBonus);
            CountChanged?.Invoke(data, throwable.Count);
        }

        private Throwable Find(GrenadeData data)
        {
            foreach (Throwable throwable in throwables)
            {
                if (throwable.Data == data)
                {
                    return throwable;
                }
            }

            throw new ArgumentException($"The player cannot carry {data.name}.");
        }

        private void OnGrenadePressed()
        {
            Toggle(0);
        }

        private void OnMolotovPressed()
        {
            Toggle(1);
        }

        private void Toggle(int index)
        {
            if (isThrowing || Time.timeScale <= 0f || index >= throwables.Length)
            {
                return;
            }

            Throwable wanted = throwables[index];
            if (held == wanted)
            {
                PutAway();
            }
            else if (wanted.Count > 0)
            {
                TakeOut(wanted);
            }
        }

        private void TakeOut(Throwable throwable)
        {
            bool wasHolding = held != null;
            held?.HandModel.SetActive(false);
            held = throwable;
            hand.localPosition = readyPosition;
            held.HandModel.SetActive(true);
            weapons.enabled = false;
            weaponSocket.SetActive(false);
            if (!wasHolding)
            {
                HeldChanged?.Invoke(true);
            }
        }

        private void PutAway()
        {
            held?.HandModel.SetActive(false);
            held = null;
            isThrowing = false;
            preview.Hide();
            weapons.enabled = true;
            weaponSocket.SetActive(true);
            HeldChanged?.Invoke(false);
        }

        private void UpdateAim()
        {
            GrenadeData data = held.Data;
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
            Grenade grenade = Instantiate(held.Prefab, aim.AimOrigin, transform.rotation);
            grenade.Launch(held.Data, velocity);
            SetCount(held.Data, held.Count - 1);
            Thrown?.Invoke(held.Data);

            isThrowing = true;
            throwTimer = ThrowDuration;
            held.HandModel.SetActive(false);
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
            if (held != null)
            {
                PutAway();
            }
        }

        [Serializable]
        private sealed class Throwable
        {
            [SerializeField] private GrenadeData data;
            [SerializeField] private Grenade prefab;
            [Tooltip("Shown in the hand while aiming.")]
            [SerializeField] private GameObject handModel;

            public GrenadeData Data => data;
            public Grenade Prefab => prefab;
            public GameObject HandModel => handModel;
            public int Count { get; set; }
            public int Bonus { get; set; }
        }
    }
}
