using UnityEngine;
using UnityEngine.UI;

public class LightBarController : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject segment1;
    public GameObject segment2;
    public GameObject segment3;

    [Header("Sprites")]
    public Sprite chargeFull;
    public Sprite chargeEmpty;

    private Image[] _segments;

    void Start()
    {
        _segments = new Image[3];
        _segments[0] = segment1.GetComponent<Image>();
        _segments[1] = segment2.GetComponent<Image>();
        _segments[2] = segment3.GetComponent<Image>();

        // Initialize as empty
        UpdateLightBar(0);
    }

    /// <summary>Updates the visuals based on player charge (0 to 3).</summary>
    public void UpdateLightBar(int charge)
    {
        for (int i = 0; i < _segments.Length; i++)
        {
            if (i < charge)
                _segments[i].sprite = chargeFull;
            else
                _segments[i].sprite = chargeEmpty;
        }
    }
}