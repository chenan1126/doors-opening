using UnityEngine;

namespace DoorsOpening
{
    /// <summary>
    /// 畫面下方的 4 格快捷欄、雙手物品與總重量。
    /// 暫用 IMGUI 繪製，正式 UI 之後再換。
    /// </summary>
    public class HotbarHUD : MonoBehaviour
    {
        [SerializeField] private PlayerInventory _inventory;
        [SerializeField] private float _slotSize = 72f;
        [SerializeField] private float _spacing = 8f;
        [SerializeField] private float _bottomMargin = 24f;

        private static readonly Color SlotColor = new Color(0f, 0f, 0f, 0.55f);
        private static readonly Color SelectedColor = new Color(1f, 0.85f, 0.4f, 0.9f);
        private static readonly Color BorderColor = new Color(1f, 1f, 1f, 0.25f);

        private GUIStyle _nameStyle;
        private GUIStyle _indexStyle;
        private GUIStyle _infoStyle;

        private void OnGUI()
        {
            if (_inventory == null) return;
            EnsureStyles();

            int count = PlayerInventory.SlotCount;
            float totalWidth = count * _slotSize + (count - 1) * _spacing;
            float x0 = (Screen.width - totalWidth) / 2f;
            float y = Screen.height - _bottomMargin - _slotSize;
            bool twoHanded = _inventory.TwoHandedItem != null;

            for (int i = 0; i < count; i++)
            {
                var rect = new Rect(x0 + i * (_slotSize + _spacing), y, _slotSize, _slotSize);
                bool selected = i == _inventory.SelectedIndex && !twoHanded;

                DrawBorder(rect, selected ? SelectedColor : BorderColor, selected ? 3f : 1f);
                DrawRect(rect, SlotColor);
                GUI.Label(new Rect(rect.x + 5f, rect.y + 2f, 20f, 18f), (i + 1).ToString(), _indexStyle);

                Pickupable item = _inventory.GetSlot(i);
                if (item != null)
                {
                    GUI.Label(rect, item.ItemName + "\n" + item.Weight.ToString("0.#") + " kg", _nameStyle);
                }
            }

            string info = "總重 " + _inventory.TotalWeight.ToString("0.#") + " kg";
            if (twoHanded)
            {
                var item = _inventory.TwoHandedItem;
                info = "雙手：" + item.ItemName + "（" + item.Weight.ToString("0.#") + " kg）    " + info;
            }
            GUI.Label(new Rect(x0, y - 26f, totalWidth, 22f), info, _infoStyle);
        }

        private void EnsureStyles()
        {
            if (_nameStyle != null) return;

            _nameStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 14,
                wordWrap = true,
            };
            _nameStyle.normal.textColor = Color.white;

            _indexStyle = new GUIStyle(GUI.skin.label) { fontSize = 12 };
            _indexStyle.normal.textColor = new Color(1f, 1f, 1f, 0.6f);

            _infoStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 15,
            };
            _infoStyle.normal.textColor = new Color(1f, 1f, 1f, 0.85f);
        }

        private static void DrawRect(Rect rect, Color color)
        {
            Color old = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = old;
        }

        private static void DrawBorder(Rect rect, Color color, float thickness)
        {
            DrawRect(new Rect(rect.x - thickness, rect.y - thickness, rect.width + thickness * 2f, rect.height + thickness * 2f), color);
        }
    }
}
