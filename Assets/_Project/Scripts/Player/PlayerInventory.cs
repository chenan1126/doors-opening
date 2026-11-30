using UnityEngine;
using UnityEngine.InputSystem;

namespace DoorsOpening
{
    /// <summary>
    /// 玩家物品欄：4 格快捷欄 + 雙手物品。
    /// - 撿起的單手物品放進第一個空格；手上只顯示選中格的物品。
    /// - 滾輪或 1～4 切換選中格，G 丟下目前選中（或雙手拿著）的物品。
    /// - 雙手物品不進欄位，且必須在欄位全空時才能拿。
    /// - 總重量與雙手物品會降低移動速度（PlayerController 讀取 SpeedMultiplier）。
    /// </summary>
    public class PlayerInventory : MonoBehaviour
    {
        public const int SlotCount = 4;

        [Header("參考")]
        [SerializeField] private Camera _camera;
        [SerializeField] private Transform _holdPoint;
        [SerializeField] private Transform _twoHandedHoldPoint;

        [Header("丟下")]
        [SerializeField] private float _dropDistance = 0.8f;
        [SerializeField] private float _dropSpeed = 1.5f;
        [SerializeField] private LayerMask _dropMask = ~0;

        [Header("負重")]
        [Tooltip("每公斤降低的速度比例")]
        [SerializeField] private float _speedLossPerKg = 0.015f;
        [Tooltip("重量造成的最低速度倍率")]
        [SerializeField] private float _minWeightMultiplier = 0.4f;
        [Tooltip("拿雙手物品時額外乘上的速度倍率")]
        [SerializeField] private float _twoHandedMultiplier = 0.5f;

        private readonly Pickupable[] _slots = new Pickupable[SlotCount];
        private Pickupable _twoHandedItem;
        private int _selected;

        public int SelectedIndex => _selected;
        public Pickupable TwoHandedItem => _twoHandedItem;
        public Pickupable GetSlot(int index) => _slots[index];

        public float TotalWeight
        {
            get
            {
                float total = _twoHandedItem != null ? _twoHandedItem.Weight : 0f;
                foreach (var item in _slots)
                {
                    if (item != null) total += item.Weight;
                }
                return total;
            }
        }

        public float SpeedMultiplier
        {
            get
            {
                float m = Mathf.Clamp(1f - TotalWeight * _speedLossPerKg, _minWeightMultiplier, 1f);
                if (_twoHandedItem != null) m *= _twoHandedMultiplier;
                return m;
            }
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            var mouse = Mouse.current;

            if (mouse != null)
            {
                float scroll = mouse.scroll.ReadValue().y;
                if (scroll < 0f) Select((_selected + 1) % SlotCount);
                else if (scroll > 0f) Select((_selected + SlotCount - 1) % SlotCount);
            }

            if (keyboard == null) return;
            if (keyboard.digit1Key.wasPressedThisFrame) Select(0);
            if (keyboard.digit2Key.wasPressedThisFrame) Select(1);
            if (keyboard.digit3Key.wasPressedThisFrame) Select(2);
            if (keyboard.digit4Key.wasPressedThisFrame) Select(3);
            if (keyboard.gKey.wasPressedThisFrame) Drop();
        }

        /// <summary>不能撿時回傳原因，可以撿則回傳 null。</summary>
        public string GetPickUpBlockReason(Pickupable item)
        {
            if (item == null || item.IsHeld) return "無法撿取";
            if (_twoHandedItem != null) return "雙手拿著" + _twoHandedItem.ItemName;
            if (item.IsTwoHanded)
            {
                return HasAnySlotItem() ? "雙手物品，需先放下其他物品" : null;
            }
            return FirstEmptySlot() < 0 ? "快捷欄已滿" : null;
        }

        public bool TryPickUp(Pickupable item)
        {
            if (GetPickUpBlockReason(item) != null) return false;

            if (item.IsTwoHanded)
            {
                _twoHandedItem = item;
                item.AttachTo(_twoHandedHoldPoint);
                return true;
            }

            int slot = FirstEmptySlot();
            _slots[slot] = item;
            item.AttachTo(_holdPoint);
            item.gameObject.SetActive(slot == _selected);
            return true;
        }

        public void Select(int index)
        {
            if (index < 0 || index >= SlotCount || index == _selected) return;

            _selected = index;
            for (int i = 0; i < SlotCount; i++)
            {
                if (_slots[i] != null) _slots[i].gameObject.SetActive(i == _selected);
            }
        }

        /// <summary>丟下雙手物品；沒有的話丟下選中格的物品。</summary>
        public void Drop()
        {
            if (_twoHandedItem != null)
            {
                DropItem(_twoHandedItem);
                _twoHandedItem = null;
            }
            else if (_slots[_selected] != null)
            {
                DropItem(_slots[_selected]);
                _slots[_selected] = null;
            }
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

        private int FirstEmptySlot()
        {
            for (int i = 0; i < SlotCount; i++)
            {
                if (_slots[i] == null) return i;
            }
            return -1;
        }

        private bool HasAnySlotItem()
        {
            foreach (var item in _slots)
            {
                if (item != null) return true;
            }
            return false;
        }
    }
}
