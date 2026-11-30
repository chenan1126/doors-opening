using UnityEngine;
using UnityEngine.InputSystem;

namespace DoorsOpening
{
    /// <summary>
    /// 玩家攜帶的物品。
    /// 戰利品（非工具）只能用手抱、一次一件，抱在視線前方偏下，按 G 放下。
    /// </summary>
    public class PlayerInventory : MonoBehaviour
    {
        [Header("參考")]
        [SerializeField] private Camera _camera;
        [SerializeField] private Transform _lootHoldPoint;

        [Header("放下")]
        [SerializeField] private float _dropDistance = 0.9f;
        [SerializeField] private float _dropSpeed = 1f;
        [SerializeField] private LayerMask _dropMask = ~0;

        private Pickupable _carriedLoot;

        public Pickupable CarriedLoot => _carriedLoot;
        public bool IsCarryingLoot => _carriedLoot != null;

        /// <summary>移動速度倍率（負重減速之後實作）。</summary>
        public float SpeedMultiplier => 1f;

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.gKey.wasPressedThisFrame)
            {
                DropLoot();
            }
        }

        /// <summary>不能撿時回傳原因，可以撿則回傳 null。</summary>
        public string GetPickUpBlockReason(Pickupable item)
        {
            if (item == null || item.IsHeld) return "無法撿取";
            if (item.IsTool) return "工具腰帶尚未開放";
            if (_carriedLoot != null) return "手上已抱著" + _carriedLoot.ItemName;
            return null;
        }

        public bool TryPickUp(Pickupable item)
        {
            if (GetPickUpBlockReason(item) != null) return false;

            _carriedLoot = item;
            item.AttachTo(_lootHoldPoint);
            return true;
        }

        public void DropLoot()
        {
            if (_carriedLoot == null) return;

            DropItem(_carriedLoot);
            _carriedLoot = null;
        }

        private void DropItem(Pickupable item)
        {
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
            item.Detach(pos, rot, dir * _dropSpeed);
        }
    }
}
