using System.Collections;
using UnityEngine;

public class WorldLightController : MonoBehaviour
{
    [Header("System Control")]
    [Tooltip("Uncheck this if you don't want the darkness cycle to happen (e.g. Boss Level).")]
    public bool enableDarknessSystem = true;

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
    public ParticleSystem windWarningVFX;
    public float warningDuration = 1.5f;

    [Header("Darkness Damage")]
    [Tooltip("How many seconds between each damage tick while in darkness.")]
    public float darknessDamageInterval = 10f;
    public int darknessDamageAmount = 1;

    private bool _isDark = false;
    private Color _baseColor;
    private Coroutine _damageCoroutine;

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

        // Only start the darkness cycle if enabled
        if (enableDarknessSystem)
        {
            StartCoroutine(DarknessCycleCoroutine());
        }
    }

    private IEnumerator DarknessCycleCoroutine()
    {
        float waitTime = Random.Range(minTimeBetweenDarkness, maxTimeBetweenDarkness);
        yield return new WaitForSeconds(waitTime);

        yield return StartCoroutine(WarningWindCoroutine());

        // Darkness hits
        directionalLight.intensity = darkIntensity;
        if (spotLight != null) spotLight.range = darkSpotRange;

        _isDark = true;

        // Start damaging the player
        if (_damageCoroutine == null)
            _damageCoroutine = StartCoroutine(DarknessDamageCoroutine());

        while (_isDark)
        {
            yield return null;
        }
    }

    private IEnumerator WarningWindCoroutine()
    {
        if (windWarningVFX != null) windWarningVFX.Play();

        float elapsed = 0f;
        float halfDur = warningDuration * 0.5f;

        while (elapsed < halfDur)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }

        while (elapsed < warningDuration)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }
    }

    public void ResetLight()
    {
        _isDark = false;
        StopAllCoroutines();

        if (_damageCoroutine != null) _damageCoroutine = null;

        StartCoroutine(RestoreLightCoroutine());
    }

    private IEnumerator RestoreLightCoroutine()
    {
        if (spotLight != null) spotLight.range = baseSpotRange;
        directionalLight.intensity = restoreIntensity;
        directionalLight.color = _baseColor;

        yield return new WaitForSeconds(1f);

        while (directionalLight.intensity > baseIntensity)
        {
            directionalLight.intensity -= Time.deltaTime * 0.2f;
            if (directionalLight.intensity < baseIntensity) directionalLight.intensity = baseIntensity;
            yield return null;
        }

        // Only restart the cycle if the system is enabled
        if (enableDarknessSystem)
        {
            StartCoroutine(DarknessCycleCoroutine());
        }
    }

    private IEnumerator DarknessDamageCoroutine()
    {
        // Wait a moment before the first damage tick so it's not instant
        yield return new WaitForSeconds(darknessDamageInterval);

        while (_isDark)
        {
            if (GlobalController.Instance != null && GlobalController.Instance.player != null)
            {
                PlayerController player = GlobalController.Instance.player.GetComponent<PlayerController>();
                if (player != null)
                {
                    player.hurt(darknessDamageAmount);
                }
            }
            yield return new WaitForSeconds(darknessDamageInterval);
        }
    }

    public bool IsDark()
    {
        return _isDark;
    }
}