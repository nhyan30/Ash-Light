using UnityEngine;

public class WorldLightController : MonoBehaviour
{
    [Header("Darkening Speed")]
    [Tooltip("How much the intensity decreases per second. 0.05 means it takes 20 seconds to go from 1 to 0.")]
    public float fadeSpeed = 0.1f;

    private Light _light;

    void Start()
    {
        _light = GetComponent<Light>();
        if (_light == null)
        {
            Debug.LogError("WorldLightController must be attached to a GameObject with a Light component!");
            return;
        }

        //_light.intensity = 1f;
    }

    void Update()
    {
        // Gradually darken the world
        //if (_light.intensity > 0f)
        //{
        //    _light.intensity -= fadeSpeed * Time.deltaTime;
        //    if (_light.intensity < 0f) _light.intensity = 0f;
        //}
    }

    /// <summary>Called by PlayerController when the Light Power is used.</summary>
    public void ResetLight()
    {
        _light.intensity += fadeSpeed;
    }
}