using System;
using ProjectOaza.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ProjectOaza.Player
{
    /// <summary>
    /// The only player script that talks to the Input System. Everything else reads values from here.
    /// </summary>
    public sealed class PlayerInputReader : MonoBehaviour
    {
        private const float StickThresholdSqr = 0.04f;

        private GameInputActions actions;
        private Vector2 lastPointerPosition;

        public event Action DashPressed;
        public event Action ReloadPressed;
        public event Action NextWeaponPressed;
        public event Action InteractPressed;
        public event Action GrenadePressed;
        public event Action MolotovPressed;
        public event Action HealPressed;
        public event Action FlashlightPressed;
        public event Action PausePressed;

        /// <summary>Weapon slot index, starting at 0.</summary>
        public event Action<int> WeaponSlotPressed;

        public Vector2 Move { get; private set; }
        public Vector2 PointerPosition { get; private set; }
        public Vector2 AimStick { get; private set; }

        /// <summary>Mouse wheel movement this frame. Positive means scrolling up.</summary>
        public float Zoom { get; private set; }

        public bool IsAttackHeld => actions.Player.Attack.IsPressed();
        public bool WasAttackPressed => actions.Player.Attack.WasPressedThisFrame();

        /// <summary>True while the player aims with a gamepad stick instead of the mouse.</summary>
        public bool IsAimingWithStick { get; private set; }

        private void Awake()
        {
            actions = new GameInputActions();
        }

        private void OnEnable()
        {
            actions.Player.Dash.performed += OnDashPerformed;
            actions.Player.Reload.performed += OnReloadPerformed;
            actions.Player.NextWeapon.performed += OnNextWeaponPerformed;
            actions.Player.WeaponSlot.performed += OnWeaponSlotPerformed;
            actions.Player.Interact.performed += OnInteractPerformed;
            actions.Player.Grenade.performed += OnGrenadePerformed;
            actions.Player.Molotov.performed += OnMolotovPerformed;
            actions.Player.Heal.performed += OnHealPerformed;
            actions.Player.Flashlight.performed += OnFlashlightPerformed;
            actions.Player.Pause.performed += OnPausePerformed;
            actions.Player.Enable();
        }

        private void OnDisable()
        {
            actions.Player.Dash.performed -= OnDashPerformed;
            actions.Player.Reload.performed -= OnReloadPerformed;
            actions.Player.NextWeapon.performed -= OnNextWeaponPerformed;
            actions.Player.WeaponSlot.performed -= OnWeaponSlotPerformed;
            actions.Player.Interact.performed -= OnInteractPerformed;
            actions.Player.Grenade.performed -= OnGrenadePerformed;
            actions.Player.Molotov.performed -= OnMolotovPerformed;
            actions.Player.Heal.performed -= OnHealPerformed;
            actions.Player.Flashlight.performed -= OnFlashlightPerformed;
            actions.Player.Pause.performed -= OnPausePerformed;
            actions.Player.Disable();
            Move = Vector2.zero;
            AimStick = Vector2.zero;
            Zoom = 0f;
        }

        private void OnDestroy()
        {
            actions.Dispose();
        }

        private void Update()
        {
            Move = Vector2.ClampMagnitude(actions.Player.Move.ReadValue<Vector2>(), 1f);
            PointerPosition = actions.Player.AimPointer.ReadValue<Vector2>();
            AimStick = actions.Player.AimStick.ReadValue<Vector2>();
            Zoom = Mathf.Clamp(actions.Player.Zoom.ReadValue<float>(), -1f, 1f);

            if (AimStick.sqrMagnitude > StickThresholdSqr)
            {
                IsAimingWithStick = true;
            }
            else if (PointerPosition != lastPointerPosition)
            {
                IsAimingWithStick = false;
            }

            lastPointerPosition = PointerPosition;
        }

        private void OnDashPerformed(InputAction.CallbackContext context)
        {
            DashPressed?.Invoke();
        }

        private void OnReloadPerformed(InputAction.CallbackContext context)
        {
            ReloadPressed?.Invoke();
        }

        private void OnNextWeaponPerformed(InputAction.CallbackContext context)
        {
            NextWeaponPressed?.Invoke();
        }

        private void OnInteractPerformed(InputAction.CallbackContext context)
        {
            InteractPressed?.Invoke();
        }

        private void OnGrenadePerformed(InputAction.CallbackContext context)
        {
            GrenadePressed?.Invoke();
        }

        private void OnMolotovPerformed(InputAction.CallbackContext context)
        {
            MolotovPressed?.Invoke();
        }

        private void OnHealPerformed(InputAction.CallbackContext context)
        {
            HealPressed?.Invoke();
        }

        private void OnFlashlightPerformed(InputAction.CallbackContext context)
        {
            FlashlightPressed?.Invoke();
        }

        private void OnPausePerformed(InputAction.CallbackContext context)
        {
            PausePressed?.Invoke();
        }

        private void OnWeaponSlotPerformed(InputAction.CallbackContext context)
        {
            // Bindings are scaled so that key 1 gives 1, key 2 gives 2... Releasing a key gives 0.
            int slot = Mathf.RoundToInt(context.ReadValue<float>());
            if (slot > 0)
            {
                WeaponSlotPressed?.Invoke(slot - 1);
            }
        }
    }
}
