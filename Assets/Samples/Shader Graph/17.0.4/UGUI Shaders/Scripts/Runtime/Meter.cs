using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

namespace Unity.UI.Shaders.Sample
{
    [AddComponentMenu("UI/ShaderGraph Samples/Meter")]
    [RequireComponent(typeof(Graphic))]
    [DisallowMultipleComponent]
    public class Meter : UIBehaviour, IMaterialModifier
    {
        [SerializeField, Range(0f, 1f)] private float _value = 0f;
        [Tooltip("Speed of the smooth fill/drain animation. Higher is faster.")]
        public float smoothSpeed = 5f;

        private static readonly string _sliderValuePropertyName = "_MeterValue";

        protected Material _material;
        private float _displayValue;

        private int? _meterValuePropertyId;
        private RectTransform _parentRectTransform; // Changed to target the parent

        private Graphic _graphic;
        public Graphic Graphic
        {
            get
            {
                if (_graphic == null)
                    _graphic = GetComponent<Graphic>();
                return _graphic;
            }
        }

        public float Value
        {
            get => _value;
            set
            {
                _value = Mathf.Clamp01(value);
            }
        }

        protected int MeterValuePropertyId
        {
            get
            {
                if (!_meterValuePropertyId.HasValue)
                    _meterValuePropertyId = Shader.PropertyToID(_sliderValuePropertyName);
                return _meterValuePropertyId.Value;
            }
        }

#if UNITY_EDITOR
        [SerializeField, HideInInspector] Material defaultMaterial;

        protected internal void AssignDefaultMaterial()
        {
            if (defaultMaterial != null)
                Graphic.material = defaultMaterial;
        }

        protected override void Reset()
        {
            base.Reset();
            Value = _value;
        }

        protected override void OnValidate()
        {
            base.OnValidate();
            _displayValue = _value;
            if (_material != null && _material.HasFloat(MeterValuePropertyId))
                _material.SetFloat(MeterValuePropertyId, _displayValue);
        }
#endif

        protected override void Start()
        {
            base.Start();
            _displayValue = _value;

            // Get the parent's RectTransform so we can shake the whole group
            if (transform.parent != null)
                _parentRectTransform = transform.parent.GetComponent<RectTransform>();

            Graphic.SetMaterialDirty();
        }

        protected override void OnDidApplyAnimationProperties()
        {
            base.OnDidApplyAnimationProperties();
            Value = _value;
        }

        public virtual Material GetModifiedMaterial(Material baseMaterial)
        {
            if (_material == null)
                _material = new Material(baseMaterial);

            if (_material.HasFloat(MeterValuePropertyId))
                _material.SetFloat(MeterValuePropertyId, _displayValue);

            return _material;
        }

        private void Update()
        {
            if (!Mathf.Approximately(_displayValue, _value))
            {
                _displayValue = Mathf.Lerp(_displayValue, _value, Time.deltaTime * smoothSpeed);

                if (Mathf.Abs(_displayValue - _value) < 0.005f)
                {
                    _displayValue = _value;
                }

                if (_material != null && _material.HasFloat(MeterValuePropertyId))
                {
                    _material.SetFloat(MeterValuePropertyId, _displayValue);
                }
            }
        }

        /// <summary>
        /// Shakes the Meter's parent UI to indicate not enough charge.
        /// </summary>
        public void TriggerShake()
        {
            if (_parentRectTransform == null) return;

            // Stop any existing shake on the parent to prevent overlapping tweens
            _parentRectTransform.DOKill();

            // Shake the parent: Duration 0.4s, Strength 15px, Vibrato 20, Randomness 90
            _parentRectTransform.DOShakePosition(0.4f, 15f, 20, 90, false, true, ShakeRandomnessMode.Harmonic);
        }

#if UNITY_EDITOR
        [MenuItem("GameObject/UI/ShaderGraph Samples/Meter", false, 30)]
        static void CreateToggleGameObject(MenuCommand command)
        {
            GameObject go = ObjectFactory.CreateGameObject("Meter", new System.Type[] { typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(RectTransformSize), typeof(Meter) });
            StageUtility.PlaceGameObjectInCurrentStage(go);
            go.GetComponent<Meter>().AssignDefaultMaterial();

            Undo.RegisterCreatedObjectUndo(go, "Create " + go.name);

            GameObject contextObject = command.context as GameObject;
            if (contextObject != null)
            {
                GameObjectUtility.SetParentAndAlign(go, contextObject);
                Undo.SetTransformParent(go.transform, contextObject.transform, "Parent " + go.name);
            }

            Selection.activeGameObject = go;
        }
#endif
    }
}