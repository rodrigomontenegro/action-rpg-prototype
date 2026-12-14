using UnityEngine;
using UnityEngine.InputSystem;

namespace ActionRpg
{
    [DisallowMultipleComponent]
    public sealed class LocomotionInput : MonoBehaviour
    {
        [SerializeField] private InputActionAsset actions;

        private (InputAction Move, InputAction Jump, InputAction Look, InputAction Attack, InputAction LockOn) keyboard;
        private (InputAction Move, InputAction Jump, InputAction Look, InputAction Attack, InputAction LockOn) gamepad;
        private int mouseCaptureFrame = -1;

        public InputActionAsset Actions
        {
            get => actions;
            set => actions = value;
        }

        private void OnEnable()
        {
            InputActionMap player = actions != null ? actions.FindActionMap("Player") : null;
            if (player?.FindAction("Move") == null || player.FindAction("Jump") == null)
            {
                Debug.LogError("LocomotionInput requires the Player/Move and Player/Jump actions.", this);
                enabled = false;
                return;
            }

            keyboard = EnableDeviceActions(player, "Keyboard&Mouse");
            gamepad = EnableDeviceActions(player, "Gamepad");
        }

        private void OnDisable()
        {
            DisposeDeviceActions(keyboard.Move);
            DisposeDeviceActions(gamepad.Move);
            keyboard = default;
            gamepad = default;
        }

        public Vector2 ReadMove()
        {
            Vector2 keyboardMove = keyboard.Move?.ReadValue<Vector2>() ?? Vector2.zero;
            Vector2 gamepadMove = gamepad.Move?.ReadValue<Vector2>() ?? Vector2.zero;
            Vector2 move = gamepadMove.sqrMagnitude > keyboardMove.sqrMagnitude ? gamepadMove : keyboardMove;
            return Vector2.ClampMagnitude(move, 1f);
        }

        public bool JumpPressedThisFrame()
        {
            return keyboard.Jump?.WasPressedThisFrame() == true || gamepad.Jump?.WasPressedThisFrame() == true;
        }

        public bool AttackPressedThisFrame()
        {
            return gamepad.Attack?.WasPressedThisFrame() == true ||
                (keyboard.Attack?.WasPressedThisFrame() == true &&
                 (mouseCaptureFrame != Time.frameCount || keyboard.Attack.activeControl?.device is Keyboard));
        }

        public bool LockOnPressedThisFrame()
        {
            return keyboard.LockOn?.WasPressedThisFrame() == true || gamepad.LockOn?.WasPressedThisFrame() == true;
        }

        public void ConsumeMouseCaptureClick()
        {
            mouseCaptureFrame = Time.frameCount;
        }

        public Vector2 ReadMouseLook()
        {
            return keyboard.Look?.activeControl?.device is Mouse
                ? keyboard.Look.ReadValue<Vector2>()
                : Vector2.zero;
        }

        public Vector2 ReadGamepadLook()
        {
            return gamepad.Look?.ReadValue<Vector2>() ?? Vector2.zero;
        }

        private static (InputAction Move, InputAction Jump, InputAction Look, InputAction Attack, InputAction LockOn)
            EnableDeviceActions(InputActionMap source, string group)
        {
            InputActionMap map = source.Clone();
            map.bindingMask = InputBinding.MaskByGroup(group);
            InputAction move = map.FindAction("Move", throwIfNotFound: true);
            InputAction jump = map.FindAction("Jump", throwIfNotFound: true);
            InputAction look = map.FindAction("Look");
            InputAction attack = map.FindAction("Attack");
            InputAction lockOn = map.FindAction("LockOn");
            move.Enable();
            jump.Enable();
            look?.Enable();
            attack?.Enable();
            lockOn?.Enable();
            return (move, jump, look, attack, lockOn);
        }

        private static void DisposeDeviceActions(InputAction move)
        {
            if (move == null)
                return;

            InputActionMap map = move.actionMap;
            map.Disable();
            map.Dispose();
        }
    }
}
