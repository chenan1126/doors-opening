using UnityEngine;
using UnityEngine.InputSystem;

namespace DoorsOpening
{
    /// <summary>
    /// 手電筒工具：在腰帶中被選中時，按 F 開關。
    /// 取消選中時燈會熄滅，重新選中時恢復先前的開關狀態。
    /// </summary>
    public class Flashlight : MonoBehaviour, IEquippable
    {
        [SerializeField] private Light _light;
        [SerializeField] private bool _startOn;

        private bool _on;
        private bool _equipped;

        private void Awake()
        {
            _on = _startOn;
            Apply();
        }

        private void Update()
        {
            if (!_equipped) return;

            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.fKey.wasPressedThisFrame)
            {
                _on = !_on;
                Apply();
            }
        }

        public void SetEquipped(bool equipped)
        {
            _equipped = equipped;
            Apply();
        }

        private void Apply()
        {
            if (_light != null) _light.enabled = _equipped && _on;
        }
    }
}
