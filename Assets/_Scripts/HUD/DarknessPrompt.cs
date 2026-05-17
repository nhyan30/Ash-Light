using UnityEngine;

public class DarknessPrompt : MonoBehaviour
{
    [Header("UI Icons (Place as children of the Player)")]
    [Tooltip("The icon shown when the player CAN use their light (e.g., a glowing lantern).")]
    public GameObject canLightIcon;
    [Tooltip("The icon shown when the player DOES NOT have enough charge (e.g., a dim lantern with an X).")]
    public GameObject noChargeIcon;

    [Header("Pulse Settings")]
    public float pulseSpeed = 4f;
    public float pulseMinScale = 0.9f;
    public float pulseMaxScale = 1.2f;

    private PlayerController _player;
    private WorldLightController _worldLight;

    void Start()
    {
        _player = GetComponent<PlayerController>();
        _worldLight = FindObjectOfType<WorldLightController>();

        // Ensure icons are hidden at start
        if (canLightIcon) canLightIcon.SetActive(false);
        if (noChargeIcon) noChargeIcon.SetActive(false);
    }

    void Update()
    {
        if (_player == null || _worldLight == null) return;

        bool isDark = _worldLight.IsDark();
        // Changed to lightCost so the icon appears when they have at least 0.3 meter
        bool hasCharge = _player.lightCharge >= _player.lightCost;

        // Determine which icon to show
        if (isDark)
        {
            if (hasCharge)
            {
                if (canLightIcon) canLightIcon.SetActive(true);
                if (noChargeIcon) noChargeIcon.SetActive(false);
            }
            else
            {
                if (canLightIcon) canLightIcon.SetActive(false);
                if (noChargeIcon) noChargeIcon.SetActive(true);
            }
        }
        else
        {
            // Hide both when the world is lit
            if (canLightIcon) canLightIcon.SetActive(false);
            if (noChargeIcon) noChargeIcon.SetActive(false);
        }

        // Apply a pulsing effect to the active icon
        float scale = Mathf.Lerp(pulseMinScale, pulseMaxScale, (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f);

        if (canLightIcon != null && canLightIcon.activeSelf)
            canLightIcon.transform.localScale = new Vector3(scale, scale, 1f);

        if (noChargeIcon != null && noChargeIcon.activeSelf)
            noChargeIcon.transform.localScale = new Vector3(scale, scale, 1f);
    }
}