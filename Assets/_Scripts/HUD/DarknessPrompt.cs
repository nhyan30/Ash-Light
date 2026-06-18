using UnityEngine;
using DG.Tweening;

public class DarknessPrompt : MonoBehaviour
{
    private PlayerController _player;
    private WorldLightController _worldLight;
    private CanvasGroup _promptCanvasGroup;

    private bool _isShowing = false;

    // Added override so the Shrine can tell the prompt to hide
    public bool ForceHide { get; set; } = false;

    void Start()
    {
        _player = GetComponent<PlayerController>();
        _worldLight = FindObjectOfType<WorldLightController>();

        // Find the UI element (named "LightPromptUI" in the HUD scene)
        GameObject promptObj = GameObject.Find("LightPromptUI");
        if (promptObj != null)
            _promptCanvasGroup = promptObj.GetComponent<CanvasGroup>();

        // Ensure it starts hidden
        if (_promptCanvasGroup != null)
        {
            _promptCanvasGroup.alpha = 0f;
            _promptCanvasGroup.interactable = false;
            _promptCanvasGroup.blocksRaycasts = false;
        }
    }

    void Update()
    {
        if (_player == null || _worldLight == null || _promptCanvasGroup == null) return;

        // If the shrine is handling the prompt, force it to hide
        if (ForceHide)
        {
            if (_isShowing)
            {
                _isShowing = false;
                _promptCanvasGroup.DOKill();
                _promptCanvasGroup.DOFade(0f, 0.3f).SetEase(Ease.InQuad);
            }
            return;
        }

        // Show only if it is dark AND the player has enough charge
        bool shouldShow = _worldLight.IsDark() && _player.lightCharge >= _player.lightCost;

        if (shouldShow && !_isShowing)
        {
            _isShowing = true;
            _promptCanvasGroup.DOFade(1f, 0.3f).SetEase(Ease.OutQuad)
                .OnComplete(() =>
                {
                    // Gentle pulse so it draws attention
                    _promptCanvasGroup.DOFade(0.5f, 0.8f)
                        .SetLoops(-1, LoopType.Yoyo)
                        .SetEase(Ease.InOutSine);
                });
        }
        else if (!shouldShow && _isShowing)
        {
            _isShowing = false;
            _promptCanvasGroup.DOKill(); // Kill any ongoing tweens
            _promptCanvasGroup.DOFade(0f, 0.3f).SetEase(Ease.InQuad);
        }
    }
}