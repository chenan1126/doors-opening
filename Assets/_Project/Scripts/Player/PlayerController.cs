using UnityEngine;
using UnityEngine.InputSystem;

namespace DoorsOpening
{
    /// <summary>
    /// 第一人稱控制：WASD 移動、滑鼠看、Shift 跑步（抱著戰利品時不能跑）、Esc 釋放滑鼠。
    /// 需要 CharacterController，攝影機放在子物件上。
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("參考")]
        [SerializeField] private Transform _cameraPivot;
        [Tooltip("可留空；有設定時依負重降低移動速度")]
        [SerializeField] private PlayerInventory _inventory;

        [Header("移動")]
        [SerializeField] private float _walkSpeed = 3.5f;
        [SerializeField] private float _runSpeed = 6f;
        [SerializeField] private float _gravity = -20f;

        [Header("視角")]
        [SerializeField] private float _mouseSensitivity = 0.1f;
        [SerializeField] private float _maxLookAngle = 85f;

        private CharacterController _controller;
        private float _pitch;
        private float _verticalVelocity;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
        }

        private void OnEnable()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            var mouse = Mouse.current;
            if (keyboard == null || mouse == null) return;

            // Esc 釋放滑鼠，點擊畫面重新鎖定
            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else if (mouse.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }

            if (Cursor.lockState == CursorLockMode.Locked)
            {
                Look(mouse);
            }
            Move(keyboard);
        }

        private void Look(Mouse mouse)
        {
            Vector2 delta = mouse.delta.ReadValue() * _mouseSensitivity;
            transform.Rotate(Vector3.up * delta.x);

            _pitch = Mathf.Clamp(_pitch - delta.y, -_maxLookAngle, _maxLookAngle);
            _cameraPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }

        private void Move(Keyboard keyboard)
        {
            float x = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
            float z = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);

            Vector3 input = Vector3.ClampMagnitude(new Vector3(x, 0f, z), 1f);
            // 抱著戰利品時無法跑步
            bool canRun = _inventory == null || !_inventory.IsCarryingLoot;
            float speed = canRun && keyboard.leftShiftKey.isPressed ? _runSpeed : _walkSpeed;
            if (_inventory != null) speed *= _inventory.SpeedMultiplier;
            Vector3 move = transform.TransformDirection(input) * speed;

            if (_controller.isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -2f;
            }
            _verticalVelocity += _gravity * Time.deltaTime;
            move.y = _verticalVelocity;

            _controller.Move(move * Time.deltaTime);
        }
    }
}
