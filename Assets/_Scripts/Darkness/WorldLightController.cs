using System.Collections;
using UnityEngine;

public class WorldLightController : MonoBehaviour
{
    [Header("Light References")]
    [Tooltip("The main Directional Light of the scene.")]
    public Light directionalLight;
    [Tooltip("The Spot Light attached to the Player.")]
    public Light spotLight;

    [Header("Light Intensities")]
    [Tooltip("The normal, calm light intensity at the start of the level.")]
    public float baseIntensity = 0.5f;
    [Tooltip("The intensity when the shadow hits.")]
    public float darkIntensity = 0.2f;
    [Tooltip("The intensity when the player uses their light power to push back the shadow.")]
    public float restoreIntensity = 1.0f;

    [Header("Spot Light Ranges")]
    [Tooltip("Spot light range at the start (0 = off).")]
    public float baseSpotRange = 0f;
    [Tooltip("Spot light range when darkness hits (15).")]
    public float darkSpotRange = 15f;

    [Header("Timing")]
    [Tooltip("Minimum seconds before the shadow hits.")]
    public float minTimeBetweenDarkness = 15f;
    [Tooltip("Maximum seconds before the shadow hits.")]
    public float maxTimeBetweenDarkness = 40f;

    [Header("Warning Effect (Lightning Flicker)")]
    public float warningDuration = 0.8f;
    public float warningFlickerHigh = 2.0f;
    public float warningFlickerLow = 0.05f;
    public int warningFlickerCount = 5;

    private bool _isDark = false;

    void Start()
    {
        if (directionalLight == null)
        {
            Debug.LogError("Directional Light is not assigned to WorldLightController!");
            return;
        }

        // Start the level at base settings
        directionalLight.intensity = baseIntensity;
        if (spotLight != null) spotLight.range = baseSpotRange;

        // Begin the shadow cycle
        StartCoroutine(DarknessCycleCoroutine());
    }

    private IEnumerator DarknessCycleCoroutine()
    {
        float waitTime = Random.Range(minTimeBetweenDarkness, maxTimeBetweenDarkness);
        yield return new WaitForSeconds(waitTime);

        yield return StartCoroutine(WarningFlickerCoroutine());

        // Darkness hits
        directionalLight.intensity = darkIntensity;
        if (spotLight != null) spotLight.range = darkSpotRange;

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
            directionalLight.intensity = warningFlickerHigh;
            yield return new WaitForSeconds(flickerTime * 0.3f);

            directionalLight.intensity = warningFlickerLow;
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
        // Instantly shut off the spotlight and flash the directional light
        if (spotLight != null) spotLight.range = baseSpotRange;
        directionalLight.intensity = restoreIntensity;

        yield return new WaitForSeconds(1f);

        // Gracefully fade directional light back down to the calm base intensity
        while (directionalLight.intensity > baseIntensity)
        {
            directionalLight.intensity -= Time.deltaTime * 0.2f;
            if (directionalLight.intensity < baseIntensity) directionalLight.intensity = baseIntensity;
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