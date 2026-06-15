using System.Collections;
using UnityEngine;

public class BloodTree : MonoBehaviour
{
    [Header("Harvesting")]
    public int hitsToHarvest = 3;
    public float hitCooldown = 0.4f;

    [Header("Shake Visual")]
    public float shakeDuration = 0.2f;
    public float shakeIntensity = 0.06f;

    [Header("Drops")]
    public GameObject foodPrefab;
    public GameObject redPowderPrefab;
    [Range(0f, 1f)]
    public float redPowerChance = 0.1f;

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

    public void onHit()
    {
        if (_isDestroyed) return;
        if (Time.time - _lastHitTime < hitCooldown) return;
        _lastHitTime = Time.time;

        _currentHits++;

        if (!_isShaking)
            StartCoroutine(shakeCoroutine());

        if (_currentHits >= hitsToHarvest)
        {
            _isDestroyed = true;
            StartCoroutine(destroyCoroutine());
        }
    }

    private IEnumerator destroyCoroutine()
    {
        _collider.enabled = false;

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

        // ── Drop loot based on chance ──
        Vector3 dropPos = originalPos;
        if (Random.value <= redPowerChance && redPowderPrefab != null)
        {
            Instantiate(redPowderPrefab, dropPos, Quaternion.identity);
        }
        else if (foodPrefab != null)
        {
            // Drop 2 to 3 food items randomly
            int foodAmount = Random.Range(2, 4);
            for (int i = 0; i < foodAmount; i++)
            {
                Vector3 offset = new Vector3(Random.Range(-1f, 1f), Random.Range(0f, 0.5f), 0f);
                Instantiate(foodPrefab, dropPos + offset, Quaternion.identity);
            }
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