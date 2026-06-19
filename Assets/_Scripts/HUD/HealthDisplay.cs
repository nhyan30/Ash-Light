using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening; // <--- ADD THIS

public class HealthDisplay : MonoBehaviour
{
    public GameObject heart1;
    public GameObject heart2;
    public GameObject heart3;
    public GameObject heart4;
    public GameObject heart5;

    public Sprite healthFull;
    public Sprite healthEmpty;

    [Header("Collectible UI")]
    public TextMeshProUGUI foodCountText;
    public TextMeshProUGUI redPowderCountText;

    private Image[] _hearts;
    private PlayerController playerController;

    void Start()
    {
        _hearts = new Image[5];

        _hearts[0] = heart1.GetComponent<Image>();
        _hearts[1] = heart2.GetComponent<Image>();
        _hearts[2] = heart3.GetComponent<Image>();
        _hearts[3] = heart4.GetComponent<Image>();
        _hearts[4] = heart5.GetComponent<Image>();

        playerController = GlobalController.Instance.player.GetComponent<PlayerController>();
    }

    void Update()
    {
        int healthRemain = playerController.health;

        for (int i = 0; i < Mathf.Min(healthRemain, _hearts.Length); ++i)
            _hearts[i].sprite = healthFull;

        for (int i = Mathf.Min(healthRemain, _hearts.Length); i < _hearts.Length; ++i)
            _hearts[i].sprite = healthEmpty;

        // ── Update Collectible Counts ──
        if (foodCountText != null)
            foodCountText.text = playerController.foodCount.ToString();

        if (redPowderCountText != null)
            redPowderCountText.text = playerController.redPowderCount.ToString();
    }

    public void StartRedPowerAnimation()
    {
        StartCoroutine(RedPowerAnimationCoroutine());
    }

    private IEnumerator RedPowerAnimationCoroutine()
    {
        playerController.healFullAnimated();
        yield break;
    }

    // ── NEW: Shake Methods ──
    public void TriggerFoodShake()
    {
        if (foodCountText != null)
        {
            RectTransform rt = foodCountText.transform.parent.GetComponent<RectTransform>();
            rt.DOKill(); // Stop any existing shake
            rt.DOShakePosition(0.4f, 15f, 20, 90, false, true, ShakeRandomnessMode.Harmonic);
        }
    }

    public void TriggerRedPowderShake()
    {
        if (redPowderCountText != null)
        {
            RectTransform rt = redPowderCountText.transform.parent.GetComponent<RectTransform>();
            rt.DOKill(); // Stop any existing shake
            rt.DOShakePosition(0.4f, 15f, 20, 90, false, true, ShakeRandomnessMode.Harmonic);
        }
    }
}