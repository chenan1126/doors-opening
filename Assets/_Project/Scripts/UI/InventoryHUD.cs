using UnityEngine;

namespace DoorsOpening
{
    /// <summary>
    /// 物品 HUD：左下角工具腰帶（2 格），下方中央顯示手上抱著的戰利品。
    /// 暫用 IMGUI 繪製，正式 UI 之後再換。
    /// </summary>
    public class InventoryHUD : MonoBehaviour
    {
        [SerializeField] private PlayerInventory _inventory;
        [SerializeField] private float _margin = 24f;
        [SerializeField] private float _slotSize = 72f;
        [SerializeField] private float _spacing = 8f;

        private static readonly Color SlotColor = new Color(0f, 0f, 0f, 0.55f);
        private static readonly Color SelectedColor = new Color(1f, 0.85f, 0.4f, 0.9f);
        private static readonly Color BorderColor = new Color(1f, 1f, 1f, 0.25f);

        private GUIStyle _lootStyle;
        private GUIStyle _nameStyle;
        private GUIStyle _indexStyle;

        private void OnGUI()
        {
            if (_inventory == null) return;
            EnsureStyles();
            DrawToolBelt();
            DrawCarriedLoot();
        }

        private void DrawToolBelt()
        {
            float y = Screen.height - _margin - _slotSize;
            // 抱著戰利品時工具不能用，腰帶變暗
            Color oldColor = GUI.color;
            if (_inventory.IsCarryingLoot) GUI.color = new Color(1f, 1f, 1f, 0.35f);

            for (int i = 0; i < PlayerInventory.BeltSize; i++)
            {
                var rect = new Rect(_margin + i * (_slotSize + _spacing), y, _slotSize, _slotSize);
                bool selected = i == _inventory.SelectedToolIndex;

                float border = selected ? 3f : 1f;
                DrawRect(new Rect(rect.x - border, rect.y - border, rect.width + border * 2f, rect.height + border * 2f),
                    selected ? SelectedColor : BorderColor);
                DrawRect(rect, SlotColor);
                GUI.Label(new Rect(rect.x + 5f, rect.y + 2f, 20f, 18f), (i + 1).ToString(), _indexStyle);

                Pickupable tool = _inventory.GetTool(i);
                if (tool != null) GUI.Label(rect, tool.ItemName, _nameStyle);
            }
            GUI.color = oldColor;
        }

        private void DrawCarriedLoot()
        {
            Pickupable loot = _inventory.CarriedLoot;
            if (loot == null) return;

            string text = "抱著：" + loot.ItemName + "（" + loot.Weight.ToString("0.#") + " kg，$" + loot.Value + "）    [G] 放下";
            GUI.Label(new Rect(0f, Screen.height - _margin - 28f, Screen.width, 28f), text, _lootStyle);
        }

        private void EnsureStyles()
        {
            if (_lootStyle != null) return;

            _lootStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 17,
            };
            _lootStyle.normal.textColor = new Color(1f, 1f, 1f, 0.9f);

            _nameStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 14,
                wordWrap = true,
            };
            _nameStyle.normal.textColor = Color.white;

            _indexStyle = new GUIStyle(GUI.skin.label) { fontSize = 12 };
            _indexStyle.normal.textColor = new Color(1f, 1f, 1f, 0.6f);
        }

        /// <summary>畫色塊，並保留目前 GUI.color 的透明度（例如腰帶變暗時）。</summary>
        private static void DrawRect(Rect rect, Color color)
        {
            Color old = GUI.color;
            GUI.color = new Color(color.r, color.g, color.b, color.a * old.a);
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = old;
        }
    }
}
