using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;

public class CreditsController : MonoBehaviour
{
    [Header("References")]
    [Tooltip("CanvasGroup for the Game Title (ASH & LIGHT).")]
    public CanvasGroup titleCanvasGroup;
    [Tooltip("CanvasGroup for the Subtitle (The journey has only begun).")]
    public CanvasGroup subtitleCanvasGroup;
    [Tooltip("CanvasGroup that wraps all the scrolling credits text/names.")]
    public CanvasGroup creditsCanvasGroup;
    [Tooltip("CanvasGroup for the 'Press U to skip' prompt.")]
    public CanvasGroup skipPromptCanvasGroup;
    [Tooltip("Solid black background image, full-screen.")]
    public Image blackBackground;


    [Header("Title Sequence Timing")]
    public float titleFadeInDuration = 3f;
    public float titleHoldDuration = 3f;
    public float subtitleFadeInDuration = 2f;
    public float subtitleHoldDuration = 4f;
    public float transitionToCreditsDuration = 2f;

    [Header("Credits Timing")]
    public float creditsFadeInDuration = 2f;
    public float skipPromptDelay = 15f;
    public float skipPromptFadeDuration = 0.5f;
    public float creditsDuration = 60f; // total time for scrolling names before auto-exit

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
        // 1. Initial state: everything invisible, background solid black
        if (titleCanvasGroup != null) titleCanvasGroup.alpha = 0f;
        if (subtitleCanvasGroup != null) subtitleCanvasGroup.alpha = 0f;
        if (creditsCanvasGroup != null) creditsCanvasGroup.alpha = 0f;
        if (skipPromptCanvasGroup != null) skipPromptCanvasGroup.alpha = 0f;
        if (blackBackground != null)
        {
            Color c = blackBackground.color; c.a = 1f; blackBackground.color = c;
        }

        // 2. Fade in the Title
        if (titleCanvasGroup != null)
        {
            titleCanvasGroup.DOFade(1f, titleFadeInDuration).SetEase(Ease.InOutQuad);
            yield return new WaitForSeconds(titleFadeInDuration + titleHoldDuration);
        }

        // 3. Fade in the Subtitle
        if (subtitleCanvasGroup != null)
        {
            subtitleCanvasGroup.DOFade(1f, subtitleFadeInDuration).SetEase(Ease.InOutQuad);
            yield return new WaitForSeconds(subtitleFadeInDuration + subtitleHoldDuration);
        }

        // 4. Fade out Title and Subtitle
        if (titleCanvasGroup != null) titleCanvasGroup.DOFade(0f, transitionToCreditsDuration).SetEase(Ease.InOutQuad);
        if (subtitleCanvasGroup != null) subtitleCanvasGroup.DOFade(0f, transitionToCreditsDuration).SetEase(Ease.InOutQuad);

        yield return new WaitForSeconds(transitionToCreditsDuration);

        // 5. Fade in the Scrolling Credits
        if (creditsCanvasGroup != null)
        {
            creditsCanvasGroup.DOFade(1f, creditsFadeInDuration).SetEase(Ease.InOutQuad);
            yield return new WaitForSeconds(creditsFadeInDuration);
        }

        // 6. Wait, then reveal the skip prompt
        yield return new WaitForSeconds(Mathf.Max(0f, skipPromptDelay));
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

        // 7. Keep scrolling until the total creditsDuration elapses
        float remaining = Mathf.Max(0f, creditsDuration - skipPromptDelay);
        yield return new WaitForSeconds(remaining);

        GoToMenu();
    }

    void Update()
    {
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