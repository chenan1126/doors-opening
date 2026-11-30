using UnityEngine;
using UnityEngine.InputSystem;

namespace DoorsOpening
{
    /// <summary>
    /// 玩家手上的物品：撿起後拿在視線前方，按 G 丟下。
    /// </summary>
    public class PlayerInventory : MonoBehaviour
    {
        [Header("參考")]
        [SerializeField] private Camera _camera;
        [SerializeField] private Transform _holdPoint;

        [Header("丟下")]
        [SerializeField] private float _dropDistance = 0.8f;
        [SerializeField] private float _dropSpeed = 1.5f;
        [SerializeField] private LayerMask _dropMask = ~0;

        private Pickupable _held;

        public Pickupable Held => _held;

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.gKey.wasPressedThisFrame)
            {
                Drop();
            }
        }

        /// <summary>不能撿時回傳原因，可以撿則回傳 null。</summary>
        public string GetPickUpBlockReason(Pickupable item)
        {
            if (item == null || item.IsHeld) return "無法撿取";
            if (_held != null) return "手上已有物品";
            return null;
        }

        public bool TryPickUp(Pickupable item)
        {
            if (GetPickUpBlockReason(item) != null) return false;

            _held = item;
            item.AttachTo(_holdPoint);
            return true;
        }

        public void Drop()
        {
            if (_held == null) return;

            Transform cam = _camera.transform;
            Vector3 dir = cam.forward;
            float dist = _dropDistance;
            // 前方有牆就放近一點，避免物品卡進牆裡
            if (Physics.Raycast(cam.position, dir, out RaycastHit hit, _dropDistance + 0.3f, _dropMask, QueryTriggerInteraction.Ignore))
            {
                dist = Mathf.Max(0.2f, hit.distance - 0.3f);
            }

            Vector3 pos = cam.position + dir * dist;
            Quaternion rot = Quaternion.Euler(0f, cam.eulerAngles.y, 0f);
            _held.Detach(pos, rot, dir * _dropSpeed);
            _held = null;
        }
    }
}
