using System.Collections;
using UnityEngine;

public class WorldLightController : MonoBehaviour
{
    [Header("Light Intensities")]
    [Tooltip("The normal, calm light intensity at the start of the level.")]
    public float baseIntensity = 0.2f;
    [Tooltip("The intensity when the shadow hits (0 = pitch black).")]
    public float darkIntensity = 0f;
    [Tooltip("The intensity when the player uses their light power to push back the shadow.")]
    public float restoreIntensity = 0.5f;

    [Header("Timing")]
    [Tooltip("Minimum seconds before the shadow hits.")]
    public float minTimeBetweenDarkness = 15f;
    [Tooltip("Maximum seconds before the shadow hits.")]
    public float maxTimeBetweenDarkness = 40f;

    [Header("Warning Effect (Lightning Flicker)")]
    [Tooltip("How long the warning flicker lasts before total darkness.")]
    public float warningDuration = 1.5f;
    [Tooltip("How bright the light flashes during the warning.")]
    public float warningFlickerHigh = 2.0f;
    [Tooltip("How dark it drops between flickers.")]
    public float warningFlickerLow = 0.05f;
    [Tooltip("How many times the light flickers before darkness.")]
    public int warningFlickerCount = 5;

    private Light _light;
    private bool _isDark = false;

    void Start()
    {
        _light = GetComponent<Light>();
        if (_light == null)
        {
            Debug.LogError("WorldLightController must be attached to a GameObject with a Light component!");
            return;
        }

        // Start the level at base intensity
        _light.intensity = baseIntensity;

        // Begin the shadow cycle
        StartCoroutine(DarknessCycleCoroutine());
    }

    private IEnumerator DarknessCycleCoroutine()
    {
        float waitTime = Random.Range(minTimeBetweenDarkness, maxTimeBetweenDarkness);
        yield return new WaitForSeconds(waitTime);

        yield return StartCoroutine(WarningFlickerCoroutine());

        _light.intensity = darkIntensity;
        _isDark = true;

        while (_isDark)
        {
            yield return null;
        }
    }

    private IEnumerator WarningFlickerCoroutine()
    {
        float elapsed = 0f;
        float flickerTime = warningDuration / warningFlickerCount;

        while (elapsed < warningDuration)
        {
            _light.intensity = warningFlickerHigh;
            yield return new WaitForSeconds(flickerTime * 0.3f);

            _light.intensity = warningFlickerLow;
            yield return new WaitForSeconds(flickerTime * 0.7f);

            elapsed += flickerTime;
        }
    }

    /// <summary>Called by PlayerController when the Light Power is used.</summary>
    public void ResetLight()
    {
        _isDark = false;
        StopAllCoroutines();
        StartCoroutine(RestoreLightCoroutine());
    }

    private IEnumerator RestoreLightCoroutine()
    {
        _light.intensity = restoreIntensity;
        yield return new WaitForSeconds(1f);

        while (_light.intensity > baseIntensity)
        {
            _light.intensity -= Time.deltaTime * 0.2f;
            if (_light.intensity < baseIntensity) _light.intensity = baseIntensity;
            yield return null;
        }

        StartCoroutine(DarknessCycleCoroutine());
    }

    /// <summary>Allows other scripts (like UI) to check if the shadow has hit.</summary>
    public bool IsDark()
    {
        return _isDark;
    }
}