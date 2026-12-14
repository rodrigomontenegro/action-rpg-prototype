using UnityEngine;
using UnityEngine.InputSystem;

namespace ActionRpg
{
    [DisallowMultipleComponent]
    public sealed class LocomotionInput : MonoBehaviour
    {
        [SerializeField] private InputActionAsset actions;

        private (InputAction Move, InputAction Jump) keyboard;
        private (InputAction Move, InputAction Jump) gamepad;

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

        private static (InputAction Move, InputAction Jump) EnableDeviceActions(InputActionMap source, string group)
        {
            InputActionMap map = source.Clone();
            map.bindingMask = InputBinding.MaskByGroup(group);
            InputAction move = map.FindAction("Move", throwIfNotFound: true);
            InputAction jump = map.FindAction("Jump", throwIfNotFound: true);
            move.Enable();
            jump.Enable();
            return (move, jump);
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
