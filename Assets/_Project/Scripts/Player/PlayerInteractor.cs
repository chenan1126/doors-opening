using UnityEngine;
using UnityEngine.InputSystem;

namespace DoorsOpening
{
    /// <summary>
    /// 從攝影機中心射線偵測可撿物品（Pickupable）或可互動物件（IInteractable），
    /// 指到時顯示提示，按 E 撿起或互動。
    /// 準星與提示暫用 IMGUI 繪製，正式 UI 之後再換。
    /// </summary>
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private Camera _camera;
        [SerializeField] private PlayerInventory _inventory;
        [SerializeField] private float _reach = 2f;
        [SerializeField] private LayerMask _mask = ~0;

        private IInteractable _interactable;
        private Pickupable _pickup;
        private string _prompt;
        private bool _canAct;
        private GUIStyle _promptStyle;

        private void Update()
        {
            _interactable = null;
            _pickup = null;
            _prompt = null;
            _canAct = false;
            if (_camera == null) return;

            Ray ray = new Ray(_camera.transform.position, _camera.transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, _reach, _mask, QueryTriggerInteraction.Collide))
            {
                _pickup = hit.collider.GetComponentInParent<Pickupable>();
                if (_pickup != null && _pickup.IsHeld) _pickup = null;
                if (_pickup == null) _interactable = hit.collider.GetComponentInParent<IInteractable>();
            }

            if (_pickup != null)
            {
                string reason = _inventory != null ? _inventory.GetPickUpBlockReason(_pickup) : "無法撿取";
                _canAct = reason == null;
                _prompt = _canAct
                    ? "[E] 撿起 " + _pickup.ItemName
                    : _pickup.ItemName + "（" + reason + "）";
            }
            else if (_interactable != null)
            {
                _canAct = true;
                _prompt = "[E] " + _interactable.Prompt;
            }

            var keyboard = Keyboard.current;
            if (_canAct && keyboard != null && keyboard.eKey.wasPressedThisFrame)
            {
                if (_pickup != null) _inventory.TryPickUp(_pickup);
                else _interactable.Interact();
            }
        }

        private void OnGUI()
        {
            if (Cursor.lockState != CursorLockMode.Locked) return;

            float cx = Screen.width / 2f;
            float cy = Screen.height / 2f;
            bool focused = _prompt != null;

            // 準星：指到可互動物件時放大並變色
            float size = focused ? 6f : 4f;
            Color old = GUI.color;
            GUI.color = focused ? new Color(1f, 0.85f, 0.4f, 1f) : new Color(1f, 1f, 1f, 0.6f);
            GUI.DrawTexture(new Rect(cx - size / 2f, cy - size / 2f, size, size), Texture2D.whiteTexture);
            GUI.color = old;

            if (!focused) return;

            if (_promptStyle == null)
            {
                _promptStyle = new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.UpperCenter,
                    fontSize = 18,
                };
            }
            _promptStyle.normal.textColor = _canAct ? Color.white : new Color(1f, 1f, 1f, 0.5f);
            GUI.Label(new Rect(cx - 200f, cy + 16f, 400f, 30f), _prompt, _promptStyle);
        }
    }
}
