using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class HealthDisplay : MonoBehaviour
{
    public GameObject heart1;
    public GameObject heart2;
    public GameObject heart3;
    public GameObject heart4;
    public GameObject heart5;

    public Sprite healthFull;
    public Sprite healthEmpty;

    [Header("Popup Settings")]
    public Vector2 offsetX;
    [SerializeField] private float displayDuration = 0.8f;
    [SerializeField] private float fadeDuration = 0.4f;
    [SerializeField] private float startAlpha = 0.5f;

    [Header("Collectible UI")]
    public TextMeshProUGUI foodCountText;
    public TextMeshProUGUI redPowderCountText;

    private Image[] _hearts;
    private PlayerController playerController;

    private Coroutine _foodPopupRoutine = null;
    private Coroutine _redPowderPopupRoutine = null;
    private int _pendingFoodGain = 0;
    private int _pendingRedPowderGain = 0;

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

        // Only update the text if a popup is NOT currently active
        if (foodCountText != null && _foodPopupRoutine == null)
            foodCountText.text = playerController.foodCount.ToString();

        if (redPowderCountText != null && _redPowderPopupRoutine == null)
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

    public void TriggerFoodShake()
    {
        if (foodCountText != null)
        {
            RectTransform rt = foodCountText.transform.parent.GetComponent<RectTransform>();
            rt.DOKill();
            rt.DOShakePosition(0.4f, 15f, 20, 90, false, true, ShakeRandomnessMode.Harmonic);
        }
    }

    public void TriggerRedPowderShake()
    {
        if (redPowderCountText != null)
        {
            RectTransform rt = redPowderCountText.transform.parent.GetComponent<RectTransform>();
            rt.DOKill();
            rt.DOShakePosition(0.4f, 15f, 20, 90, false, true, ShakeRandomnessMode.Harmonic);
        }
    }

    // --- NEW: Geo Style Collection Popups ---
    public void ShowFoodGain()
    {
        if (foodCountText != null)
        {
            _pendingFoodGain++;
            if (_foodPopupRoutine == null)
                _foodPopupRoutine = StartCoroutine(GainTextRoutine(foodCountText, true));
        }
    }

    public void ShowRedPowderGain()
    {
        if (redPowderCountText != null)
        {
            _pendingRedPowderGain++;
            if (_redPowderPopupRoutine == null)
                _redPowderPopupRoutine = StartCoroutine(GainTextRoutine(redPowderCountText, false));
        }
    }

    private IEnumerator GainTextRoutine(TextMeshProUGUI originalText, bool isFood)
    {
        // Clone the text object
        GameObject gainObj = Instantiate(originalText.gameObject, originalText.transform.parent);
        gainObj.name = originalText.name + "_Gain";
        TextMeshProUGUI gainText = gainObj.GetComponent<TextMeshProUGUI>();

        gainText.color = new Color(originalText.color.r, originalText.color.g, originalText.color.b, 0.5f);
        gainText.alignment = originalText.alignment;

        // Stay exactly in one place (no movement)
        gainText.rectTransform.anchoredPosition = originalText.rectTransform.anchoredPosition + offsetX;

        float timer = 0f;
        int displayedAmount = 0;

        while (timer < displayDuration)
        {
            int currentPending = isFood ? _pendingFoodGain : _pendingRedPowderGain;

            if (currentPending > displayedAmount)
            {
                displayedAmount = currentPending;
                timer = 0f; // restart popup if more collectibles are gained
            }

            gainText.text = "+" + displayedAmount;

            float alpha = startAlpha;

            // Start fading during the last fadeDuration seconds
            if (timer >= displayDuration - fadeDuration)
            {
                float fadeTimer = timer - (displayDuration - fadeDuration);
                alpha = Mathf.Lerp(startAlpha, 0f, fadeTimer / fadeDuration);
            }

            Color c = gainText.color;
            c.a = alpha;
            gainText.color = c;

            timer += Time.deltaTime;
            yield return null;
        }

        // Update the main text now that the popup has faded
        if (isFood)
        {
            foodCountText.text = playerController.foodCount.ToString();
            _pendingFoodGain = 0;
            _foodPopupRoutine = null;
        }
        else
        {
            redPowderCountText.text = playerController.redPowderCount.ToString();
            _pendingRedPowderGain = 0;
            _redPowderPopupRoutine = null;
        }

        Color finalColor = gainText.color;
        finalColor.a = 0f;
        gainText.color = finalColor;
        yield return null; // ensures one rendered frame at alpha 0

        Destroy(gainObj);
    }
}