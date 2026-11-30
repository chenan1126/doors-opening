using UnityEngine;

namespace DoorsOpening
{
    /// <summary>
    /// 物品 HUD：下方中央顯示手上抱著的戰利品。
    /// 暫用 IMGUI 繪製，正式 UI 之後再換。
    /// </summary>
    public class InventoryHUD : MonoBehaviour
    {
        [SerializeField] private PlayerInventory _inventory;
        [SerializeField] private float _margin = 24f;

        private GUIStyle _lootStyle;

        private void OnGUI()
        {
            if (_inventory == null) return;
            EnsureStyles();
            DrawCarriedLoot();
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
        }
    }
}
