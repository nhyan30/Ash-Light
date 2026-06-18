using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;

public class CreditsController : MonoBehaviour
{
    [Header("References")]
    [Tooltip("CanvasGroup that wraps all the credits text/names. Fades in on start.")]
    public CanvasGroup creditsCanvasGroup;
    [Tooltip("CanvasGroup for the 'Press U to skip' prompt.")]
    public CanvasGroup skipPromptCanvasGroup;
    [Tooltip("Solid black background image, full-screen.")]
    public Image blackBackground;

    [Header("Scrolling (optional)")]
    [Tooltip("Optional RectTransform containing the credits names that scrolls upward.")]
    public RectTransform scrollingContent;
    public float scrollSpeed = 60f; // pixels per second

    [Header("Timing")]
    public float fadeInDuration = 2f;
    public float skipPromptDelay = 15f;
    public float skipPromptFadeDuration = 0.5f;
    public float creditsDuration = 60f; // total time before auto-exit

    [Header("Scene")]
    public string menuSceneName = "Menu";

    private InputAction _interactAction;
    private bool _canSkip = false;
    private bool _exiting = false;

    void Awake()
    {
        _interactAction = new InputAction("Interact", binding: "<Keyboard>/u");
        _interactAction.AddBinding("<Gamepad>/buttonNorth");
    }

    void OnEnable() { _interactAction.Enable(); }
    void OnDisable() { _interactAction.Disable(); }

    IEnumerator Start()
    {
        // Initial state: credits invisible, prompt invisible, background solid black
        if (creditsCanvasGroup != null) creditsCanvasGroup.alpha = 0f;
        if (skipPromptCanvasGroup != null) skipPromptCanvasGroup.alpha = 0f;
        if (blackBackground != null)
        {
            Color c = blackBackground.color; c.a = 1f; blackBackground.color = c;
        }

        // Fade IN the credits content from black
        if (creditsCanvasGroup != null)
        {
            creditsCanvasGroup.DOFade(1f, fadeInDuration).SetEase(Ease.InOutQuad);
            yield return new WaitForSeconds(fadeInDuration);
        }

        // Wait, then reveal the skip prompt
        yield return new WaitForSeconds(Mathf.Max(0f, skipPromptDelay - fadeInDuration));
        _canSkip = true;

        if (skipPromptCanvasGroup != null)
        {
            skipPromptCanvasGroup
                .DOFade(1f, skipPromptFadeDuration)
                .SetEase(Ease.InOutQuad)
                .OnComplete(() =>
                {
                    // Gentle pulse so it draws attention
                    skipPromptCanvasGroup.DOFade(0.5f, 0.8f)
                        .SetLoops(-1, LoopType.Yoyo)
                        .SetEase(Ease.InOutSine);
                });
        }

        // Keep scrolling/playing until the total creditsDuration elapses
        float remaining = Mathf.Max(0f, creditsDuration - skipPromptDelay);
        yield return new WaitForSeconds(remaining);

        GoToMenu();
    }

    void Update()
    {
        // Optional scroll
        if (scrollingContent != null)
        {
            Vector2 pos = scrollingContent.anchoredPosition;
            pos.y += scrollSpeed * Time.deltaTime;
            scrollingContent.anchoredPosition = pos;
        }

        // Skip
        if (_canSkip && !_exiting && _interactAction.WasPressedThisFrame())
            GoToMenu();
    }

    private void GoToMenu()
    {
        if (_exiting) return;
        _exiting = true;
        StartCoroutine(GoToMenuRoutine());
    }

    private IEnumerator GoToMenuRoutine()
    {
        // Quick fade-out for a clean transition back to menu
        if (creditsCanvasGroup != null)
        {
            creditsCanvasGroup.DOKill();
            creditsCanvasGroup.DOFade(0f, 0.8f).SetEase(Ease.InOutQuad);
        }
        if (skipPromptCanvasGroup != null)
        {
            skipPromptCanvasGroup.DOKill();
            skipPromptCanvasGroup.DOFade(0f, 0.8f).SetEase(Ease.InOutQuad);
        }
        yield return new WaitForSeconds(0.8f);

        SceneManager.LoadScene(menuSceneName);
    }
}