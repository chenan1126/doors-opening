using UnityEngine;
using UnityEngine.Rendering;

namespace DoorsOpening
{
    /// <summary>
    /// 可撿取的物品：名稱、重量（公斤）、價值。
    /// 需要 Rigidbody，放在地上時受物理影響，拿在手上時改為 Kinematic 並關閉碰撞。
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class Pickupable : MonoBehaviour
    {
        [SerializeField] private string _itemName = "物品";
        [SerializeField, Min(0f)] private float _weight = 1f;
        [SerializeField, Min(0)] private int _value = 10;
        [Tooltip("雙手物品：不進快捷欄、不能與其他物品同時拿，移動速度大幅降低")]
        [SerializeField] private bool _isTwoHanded;

        private Rigidbody _rigidbody;
        private Collider[] _colliders;
        private Renderer[] _renderers;
        private ShadowCastingMode[] _shadowModes;
        private RigidbodyInterpolation _interpolation;
        private uint[] _renderingLayers;

        /// <summary>
        /// 手持時改用的 Rendering Layer。手電筒只照 Default，不照這層，避免近距離過曝；
        /// 電梯燈等環境光需勾選這層，手持物品才會被照亮。
        /// </summary>
        private const string HeldRenderingLayerName = "HeldItem";

        public string ItemName => _itemName;
        public float Weight => _weight;
        public int Value => _value;
        public bool IsTwoHanded => _isTwoHanded;
        public bool IsHeld { get; private set; }

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            _colliders = GetComponentsInChildren<Collider>();
            _renderers = GetComponentsInChildren<Renderer>();
            _shadowModes = new ShadowCastingMode[_renderers.Length];
            _renderingLayers = new uint[_renderers.Length];
            for (int i = 0; i < _renderers.Length; i++)
            {
                _shadowModes[i] = _renderers[i].shadowCastingMode;
                _renderingLayers[i] = _renderers[i].renderingLayerMask;
            }
            _interpolation = _rigidbody.interpolation;
        }

        /// <summary>撿起：關閉物理與碰撞，掛到手持點下。</summary>
        public void AttachTo(Transform holdPoint)
        {
            IsHeld = true;
            _rigidbody.isKinematic = true;
            _rigidbody.interpolation = RigidbodyInterpolation.None;
            SetCollidersEnabled(false);
            // 手持物品不投影，避免擋住手電筒
            int heldLayer = RenderingLayerMask.NameToRenderingLayer(HeldRenderingLayerName);
            foreach (var r in _renderers)
            {
                r.shadowCastingMode = ShadowCastingMode.Off;
                if (heldLayer >= 0) r.renderingLayerMask = 1u << heldLayer;
            }

            transform.SetParent(holdPoint, false);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
        }

        /// <summary>丟下：脫離手持點，恢復物理。</summary>
        public void Detach(Vector3 position, Quaternion rotation, Vector3 velocity)
        {
            IsHeld = false;
            gameObject.SetActive(true);
            transform.SetParent(null, true);
            transform.SetPositionAndRotation(position, rotation);

            for (int i = 0; i < _renderers.Length; i++)
            {
                _renderers[i].shadowCastingMode = _shadowModes[i];
                _renderers[i].renderingLayerMask = _renderingLayers[i];
            }
            SetCollidersEnabled(true);
            _rigidbody.interpolation = _interpolation;
            _rigidbody.isKinematic = false;
            _rigidbody.linearVelocity = velocity;
            _rigidbody.angularVelocity = Vector3.zero;
        }

        private void SetCollidersEnabled(bool enabled)
        {
            foreach (var c in _colliders) c.enabled = enabled;
        }
    }
}
