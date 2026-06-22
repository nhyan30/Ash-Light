using System.Collections;
using UnityEngine;

public class WorldLightController : MonoBehaviour
{
    [Header("Light References")]
    public Light directionalLight;
    public Light spotLight;

    [Header("Light Intensities")]
    public float baseIntensity = 0.5f;
    public float darkIntensity = 0.2f;
    public float restoreIntensity = 1.0f;

    [Header("Spot Light Ranges")]
    public float baseSpotRange = 0f;
    public float darkSpotRange = 15f;

    [Header("Timing")]
    public float minTimeBetweenDarkness = 15f;
    public float maxTimeBetweenDarkness = 40f;

    [Header("Warning Effect (Wind System)")]
    [Tooltip("Assign a Particle System with leaves or dust blowing sideways.")]
    public ParticleSystem windWarningVFX;
    public float warningDuration = 1.5f;
    //public Color warningColor = new Color(0.3f, 0.2f, 0.2f, 1f); // Subtle dark red/brown
    //public Color darkColor = new Color(0.1f, 0.1f, 0.15f, 1f);   // Cold dark blue

    private bool _isDark = false;
    private Color _baseColor;

    void Start()
    {
        if (directionalLight == null)
        {
            Debug.LogError("Directional Light is not assigned to WorldLightController!");
            return;
        }

        _baseColor = directionalLight.color;
        directionalLight.intensity = baseIntensity;
        if (spotLight != null) spotLight.range = baseSpotRange;

        StartCoroutine(DarknessCycleCoroutine());
    }

    private IEnumerator DarknessCycleCoroutine()
    {
        float waitTime = Random.Range(minTimeBetweenDarkness, maxTimeBetweenDarkness);
        yield return new WaitForSeconds(waitTime);

        yield return StartCoroutine(WarningWindCoroutine());

        // Darkness hits
        directionalLight.intensity = darkIntensity;
        //directionalLight.color = darkColor;
        if (spotLight != null) spotLight.range = darkSpotRange;

        _isDark = true;

        while (_isDark)
        {
            yield return null;
        }
    }

    private IEnumerator WarningWindCoroutine()
    {
        // Play the wind particles
        if (windWarningVFX != null)
        {
            windWarningVFX.Play();
        }

        float elapsed = 0f;
        float halfDur = warningDuration * 0.5f;

        // Fade to warning color
        while (elapsed < halfDur)
        {
            //directionalLight.color = Color.Lerp(_baseColor, warningColor, elapsed / halfDur);
            elapsed += Time.deltaTime;
            yield return null;
        }

        // Fade to dark color
        while (elapsed < warningDuration)
        {
            //directionalLight.color = Color.Lerp(warningColor, darkColor, (elapsed - halfDur) / halfDur);
            elapsed += Time.deltaTime;
            yield return null;
        }

        //directionalLight.color = darkColor;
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
        if (spotLight != null) spotLight.range = baseSpotRange;
        directionalLight.intensity = restoreIntensity;
        directionalLight.color = _baseColor; // Restore the original light color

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

    public bool IsDark()
    {
        return _isDark;
    }
}