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
        // 1. Wait for a random amount of time
        float waitTime = Random.Range(minTimeBetweenDarkness, maxTimeBetweenDarkness);
        yield return new WaitForSeconds(waitTime);

        // 2. Play the warning lightning flicker
        yield return StartCoroutine(WarningFlickerCoroutine());

        // 3. Hit total darkness
        _light.intensity = darkIntensity;
        _isDark = true;

        // 4. Wait here indefinitely until the player uses their light power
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
            // Quick bright flash (simulates lightning/shadow recoiling)
            _light.intensity = warningFlickerHigh;
            yield return new WaitForSeconds(flickerTime * 0.3f);

            // Drop to near-dark
            _light.intensity = warningFlickerLow;
            yield return new WaitForSeconds(flickerTime * 0.7f);

            elapsed += flickerTime;
        }
    }

    /// <summary>Called by PlayerController when the Light Power is used.</summary>
    public void ResetLight()
    {
        // Stop any ongoing cycles (like if the player uses power DURING the warning flicker)
        //StopAllCoroutines();

        // Start the restoration process
        StartCoroutine(RestoreLightCoroutine());
    }

    private IEnumerator RestoreLightCoroutine()
    {
        _isDark = false;

        // Instantly push back the shadow with a bright flash
        _light.intensity = restoreIntensity;

        // Hold the bright light for a moment so the player feels the relief
        yield return new WaitForSeconds(1.5f);

        // Gracefully fade the world light back down to the calm base intensity
        while (_light.intensity > baseIntensity)
        {
            _light.intensity -= Time.deltaTime * 0.2f; // Speed of fading back to normal
            if (_light.intensity < baseIntensity) _light.intensity = baseIntensity;
            yield return null;
        }

        // Once returned to normal, restart the random shadow cycle
        //StartCoroutine(DarknessCycleCoroutine());
    }
}