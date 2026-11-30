using UnityEngine;

namespace DoorsOpening
{
    /// <summary>
    /// 可撿取的物品：名稱、重量（公斤）、價值。
    /// 需要 Rigidbody，放在地上時受物理影響，拿在手上時改為 Kinematic。
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class Pickupable : MonoBehaviour
    {
        [SerializeField] private string _itemName = "物品";
        [SerializeField, Min(0f)] private float _weight = 1f;
        [SerializeField, Min(0)] private int _value = 10;

        public string ItemName => _itemName;
        public float Weight => _weight;
        public int Value => _value;
    }
}
