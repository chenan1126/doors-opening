using UnityEngine;
using UnityEngine.InputSystem;

namespace DoorsOpening
{
    /// <summary>
    /// 電梯雙開門：左右兩片門板沿 X 軸滑開 / 關上。
    /// 測試用：在 Game 視窗按空白鍵切換開關。
    /// </summary>
    public class ElevatorDoor : MonoBehaviour
    {
        [Header("門板")]
        [SerializeField] private Transform _leftDoor;
        [SerializeField] private Transform _rightDoor;

        [Header("設定")]
        [SerializeField] private float _slideDistance = 1.2f;
        [SerializeField] private float _slideTime = 1.0f;

        private Vector3 _leftClosed;
        private Vector3 _rightClosed;
        private float _openAmount;   // 0 = 全關，1 = 全開
        private bool _wantOpen;

        public bool IsOpen => _openAmount >= 1f;
        public bool IsClosed => _openAmount <= 0f;

        private void Start()
        {
            _leftClosed = _leftDoor.localPosition;
            _rightClosed = _rightDoor.localPosition;
        }

        private void Update()
        {
            // 測試用：空白鍵切換
            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                Toggle();
            }

            float target = _wantOpen ? 1f : 0f;
            _openAmount = Mathf.MoveTowards(_openAmount, target, Time.deltaTime / _slideTime);

            float offset = Mathf.SmoothStep(0f, _slideDistance, _openAmount);
            _leftDoor.localPosition = _leftClosed + Vector3.left * offset;
            _rightDoor.localPosition = _rightClosed + Vector3.right * offset;
        }

        public void Open() => _wantOpen = true;
        public void Close() => _wantOpen = false;
        public void Toggle() => _wantOpen = !_wantOpen;
    }
}
