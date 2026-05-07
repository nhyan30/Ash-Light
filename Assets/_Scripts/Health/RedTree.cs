using System.Collections;
using UnityEngine;

public class RedTree : MonoBehaviour
{
    [Header("Harvesting")]
    public int hitsToHarvest = 3;           // How many hits to destroy the tree
    public float hitCooldown = 0.4f;

    [Header("Shake Visual")]
    public float shakeDuration = 0.2f;
    public float shakeIntensity = 0.06f;

    private Transform _transform;
    private SpriteRenderer _spriteRenderer;
    private Collider2D _collider;
    private bool _isShaking;
    private bool _isDestroyed;
    private float _lastHitTime;
    private int _currentHits;

    void Start()
    {
        _transform = GetComponent<Transform>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _collider = GetComponent<Collider2D>();
        _lastHitTime = -1f;
        _currentHits = 0;
        _isDestroyed = false;
    }

    /// <summary>Called by PlayerController when the nail hits this tree.</summary>
    public void onHit()
    {
        if (_isDestroyed) return;
        if (Time.time - _lastHitTime < hitCooldown) return;
        _lastHitTime = Time.time;

        _currentHits++;

        if (!_isShaking)
            StartCoroutine(shakeCoroutine());

        // Final hit -> destroy
        if (_currentHits >= hitsToHarvest)
        {
            _isDestroyed = true;
            StartCoroutine(destroyCoroutine());
        }
    }

    private IEnumerator destroyCoroutine()
    {
        // Prevent further hits
        _collider.enabled = false;

        // Intense shake + fade out
        Vector3 originalPos = _transform.position;
        float duration = 0.35f;
        float elapsed = 0f;
        float intensity = shakeIntensity * 4f;

        while (elapsed < duration)
        {
            float x = Random.Range(-intensity, intensity);
            float y = Random.Range(-intensity, intensity);
            _transform.position = originalPos + new Vector3(x, y, 0f);

            Color c = _spriteRenderer.color;
            c.a = 1f - (elapsed / duration);
            _spriteRenderer.color = c;

            elapsed += Time.deltaTime;
            yield return null;
        }

        // Trigger the Red Power animation on the HUD
        HealthDisplay hud = FindAnyObjectByType<HealthDisplay>();
        if (hud != null)
        {
            hud.StartRedPowerAnimation();
        }

        Destroy(gameObject);
    }

    private IEnumerator shakeCoroutine()
    {
        _isShaking = true;
        Vector3 originalPos = _transform.position;
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            float x = Random.Range(-shakeIntensity, shakeIntensity);
            float y = Random.Range(-shakeIntensity, shakeIntensity);
            _transform.position = originalPos + new Vector3(x, y, 0f);
            elapsed += Time.deltaTime;
            yield return null;
        }

        _transform.position = originalPos;
        _isShaking = false;
    }
}