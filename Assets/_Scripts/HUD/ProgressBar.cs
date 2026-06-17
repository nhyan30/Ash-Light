using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class ProgressBar : MonoBehaviour
{
    [Tooltip("The UI Image component set to 'Filled'.")]
    public Image fillImage;

    [Tooltip("How fast the bar visually catches up to the actual value.")]
    public float smoothSpeed = 5f;

    [Header("Shake Feedback")]
    [Tooltip("The parent RectTransform to shake when TriggerShake is called.")]
    public RectTransform parentRectTransform;

    private float _targetValue = 0f;

    void Start()
    {
        if (fillImage == null)
            fillImage = GetComponent<Image>();

        if (parentRectTransform == null && transform.parent != null)
            parentRectTransform = transform.parent.GetComponent<RectTransform>();

        fillImage.fillAmount = _targetValue;
    }

    void Update()
    {
        // Smoothly interpolate the visual fill towards the target value
        if (!Mathf.Approximately(fillImage.fillAmount, _targetValue))
        {
            fillImage.fillAmount = Mathf.Lerp(fillImage.fillAmount, _targetValue, Time.deltaTime * smoothSpeed);

            if (Mathf.Abs(fillImage.fillAmount - _targetValue) < 0.005f)
                fillImage.fillAmount = _targetValue;
        }
    }

    /// <summary>
    /// Sets the progress bar value (0 to 1).
    /// </summary>
    public void SetValue(float newValue)
    {
        _targetValue = Mathf.Clamp01(newValue);
    }

    /// <summary>
    /// Shakes the parent UI group (used when the player lacks enough charge).
    /// </summary>
    public void TriggerShake()
    {
        if (parentRectTransform == null) return;

        parentRectTransform.DOKill();
        parentRectTransform.DOShakePosition(0.4f, 15f, 20, 90, false, true, ShakeRandomnessMode.Harmonic);
    }
}