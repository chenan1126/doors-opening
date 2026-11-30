using UnityEngine;
using UnityEngine.InputSystem;

namespace DoorsOpening
{
    /// <summary>
    /// 玩家手電筒：按 F 開關。SpotLight 放在攝影機子物件上，跟著視角轉。
    /// </summary>
    public class Flashlight : MonoBehaviour
    {
        [SerializeField] private Light _light;
        [SerializeField] private bool _startOn;

        private void Start()
        {
            if (_light != null) _light.enabled = _startOn;
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (_light == null || keyboard == null) return;

            if (keyboard.fKey.wasPressedThisFrame)
            {
                _light.enabled = !_light.enabled;
            }
        }
    }
}
