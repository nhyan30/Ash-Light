using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance;

    private Vector3 _shakeOffset = Vector3.zero;
    private float _shakeTimer = 0f;
    private float _shakeDuration = 0f;
    private float _shakeMagnitude = 0f;

    void Awake()
    {
        Instance = this;
    }

    public void Shake(float duration, float magnitude)
    {
        _shakeDuration = duration;
        _shakeTimer = duration;
        _shakeMagnitude = magnitude;
    }

    void Update()
    {
        if (_shakeTimer > 0)
        {
            _shakeTimer -= Time.unscaledDeltaTime;

            float x = Random.Range(-1f, 1f) * _shakeMagnitude;
            float y = Random.Range(-1f, 1f) * _shakeMagnitude;
            
            _shakeOffset = new Vector3(x, y, 0);

            if (_shakeTimer <= 0)
            {
                _shakeOffset = Vector3.zero;
                _shakeTimer = 0;
            }
        }
        else
        {
            _shakeOffset = Vector3.zero;
        }
    }

    /// <summary>
    /// Called by CameraFollow to get how much it should shake this frame.
    /// </summary>
    public Vector3 GetShakeOffset()
    {
        return _shakeOffset;
    }
}