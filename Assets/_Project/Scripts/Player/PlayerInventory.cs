using UnityEngine;
using UnityEngine.InputSystem;

namespace DoorsOpening
{
    /// <summary>
    /// 玩家攜帶的物品。
    /// - 戰利品（非工具）只能用手抱、一次一件，抱在視線前方偏下。
    /// - 工具放進固定 2 格的工具腰帶，1、2 切換選中格，選中的工具拿在手上。
    /// - 抱著戰利品時工具收起、無法使用（手電筒自動關閉）。
    /// - G：抱著戰利品時放下戰利品，否則放下選中的工具。
    /// </summary>
    public class PlayerInventory : MonoBehaviour
    {
        public const int BeltSize = 2;

        [Header("參考")]
        [SerializeField] private Camera _camera;
        [SerializeField] private Transform _lootHoldPoint;
        [SerializeField] private Transform _toolHoldPoint;

        [Header("工具腰帶")]
        [Tooltip("開局放進腰帶的工具，依序放入第 1、2 格")]
        [SerializeField] private Pickupable[] _startingTools;

        [Header("負重")]
        [Tooltip("每公斤降低的速度比例")]
        [SerializeField] private float _speedLossPerKg = 0.02f;
        [Tooltip("最低速度倍率")]
        [SerializeField] private float _minSpeedMultiplier = 0.35f;

        [Header("放下")]
        [SerializeField] private float _dropDistance = 0.9f;
        [SerializeField] private float _dropSpeed = 1f;
        [SerializeField] private LayerMask _dropMask = ~0;

        private readonly Pickupable[] _belt = new Pickupable[BeltSize];
        private int _selectedTool;
        private Pickupable _carriedLoot;

        public Pickupable CarriedLoot => _carriedLoot;
        public bool IsCarryingLoot => _carriedLoot != null;
        public int SelectedToolIndex => _selectedTool;
        public Pickupable GetTool(int index) => _belt[index];

        /// <summary>總重量：目前只計算抱著的戰利品，工具不計。</summary>
        public float TotalWeight => _carriedLoot != null ? _carriedLoot.Weight : 0f;

        /// <summary>移動速度倍率：越重越慢，最低 _minSpeedMultiplier。</summary>
        public float SpeedMultiplier => Mathf.Clamp(1f - TotalWeight * _speedLossPerKg, _minSpeedMultiplier, 1f);

        private void Start()
        {
            if (_startingTools == null) return;
            foreach (var tool in _startingTools)
            {
                if (tool != null) TryPickUp(tool);
            }
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (keyboard.digit1Key.wasPressedThisFrame) SelectTool(0);
            if (keyboard.digit2Key.wasPressedThisFrame) SelectTool(1);

            if (keyboard.gKey.wasPressedThisFrame)
            {
                if (IsCarryingLoot) DropLoot();
                else DropSelectedTool();
            }
        }

        /// <summary>不能撿時回傳原因，可以撿則回傳 null。</summary>
        public string GetPickUpBlockReason(Pickupable item)
        {
            if (item == null || item.IsHeld) return "無法撿取";
            if (item.IsTool) return FirstEmptyBeltSlot() < 0 ? "工具腰帶已滿" : null;
            if (_carriedLoot != null) return "手上已抱著" + _carriedLoot.ItemName;
            return null;
        }

        public bool TryPickUp(Pickupable item)
        {
            if (GetPickUpBlockReason(item) != null) return false;

            if (item.IsTool)
            {
                _belt[FirstEmptyBeltSlot()] = item;
                item.AttachTo(_toolHoldPoint);
                RefreshTools();
            }
            else
            {
                _carriedLoot = item;
                item.AttachTo(_lootHoldPoint);
                RefreshTools();
            }
            return true;
        }

        public void SelectTool(int index)
        {
            if (index < 0 || index >= BeltSize || index == _selectedTool) return;

            _selectedTool = index;
            RefreshTools();
        }

        public void DropLoot()
        {
            if (_carriedLoot == null) return;

            DropItem(_carriedLoot);
            _carriedLoot = null;
            RefreshTools();
        }

        public void DropSelectedTool()
        {
            Pickupable tool = _belt[_selectedTool];
            if (tool == null) return;

            _belt[_selectedTool] = null;
            SetEquipped(tool, false);
            DropItem(tool);
        }

        /// <summary>
        /// 只顯示並啟用選中格的工具。抱著戰利品時雙手沒空，所有工具收起且無法使用
        /// （手電筒會熄滅，放下戰利品後恢復先前的開關狀態）。
        /// </summary>
        private void RefreshTools()
        {
            for (int i = 0; i < BeltSize; i++)
            {
                Pickupable tool = _belt[i];
                if (tool == null) continue;

                bool active = i == _selectedTool && !IsCarryingLoot;
                tool.gameObject.SetActive(active);
                SetEquipped(tool, active);
            }
        }

        private static void SetEquipped(Pickupable tool, bool equipped)
        {
            foreach (var e in tool.GetComponents<IEquippable>()) e.SetEquipped(equipped);
        }

        private int FirstEmptyBeltSlot()
        {
            for (int i = 0; i < BeltSize; i++)
            {
                if (_belt[i] == null) return i;
            }
            return -1;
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
