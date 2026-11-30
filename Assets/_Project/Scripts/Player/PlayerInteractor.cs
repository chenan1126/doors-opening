using UnityEngine;
using UnityEngine.InputSystem;

namespace DoorsOpening
{
    /// <summary>
    /// 從攝影機中心射線偵測 IInteractable，指到時顯示提示，按 E 互動。
    /// 準星與提示暫用 IMGUI 繪製，正式 UI 之後再換。
    /// </summary>
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private Camera _camera;
        [SerializeField] private float _reach = 2f;
        [SerializeField] private LayerMask _mask = ~0;

        private IInteractable _current;
        private GUIStyle _promptStyle;

        private void Update()
        {
            _current = null;
            if (_camera == null) return;

            Ray ray = new Ray(_camera.transform.position, _camera.transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, _reach, _mask, QueryTriggerInteraction.Collide))
            {
                _current = hit.collider.GetComponentInParent<IInteractable>();
            }

            var keyboard = Keyboard.current;
            if (_current != null && keyboard != null && keyboard.eKey.wasPressedThisFrame)
            {
                _current.Interact();
            }
        }

        private void OnGUI()
        {
            if (Cursor.lockState != CursorLockMode.Locked) return;

            float cx = Screen.width / 2f;
            float cy = Screen.height / 2f;

            // 準星：指到可互動物件時放大並變色
            float size = _current != null ? 6f : 4f;
            Color old = GUI.color;
            GUI.color = _current != null ? new Color(1f, 0.85f, 0.4f, 1f) : new Color(1f, 1f, 1f, 0.6f);
            GUI.DrawTexture(new Rect(cx - size / 2f, cy - size / 2f, size, size), Texture2D.whiteTexture);
            GUI.color = old;

            if (_current == null) return;

            if (_promptStyle == null)
            {
                _promptStyle = new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.UpperCenter,
                    fontSize = 18,
                };
                _promptStyle.normal.textColor = Color.white;
            }
            GUI.Label(new Rect(cx - 200f, cy + 16f, 400f, 30f), "[E] " + _current.Prompt, _promptStyle);
        }
    }
}
