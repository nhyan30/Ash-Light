using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class ControlsOverlay : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("The CanvasGroup containing the controls image and background.")]
    public CanvasGroup overlayCanvasGroup;
    public float fadeDuration = 0.5f;

    private InputAction _interactAction;
    private PlayerController _playerController;
    private Canvas _hudCanvas; // Dynamically found HUD canvas

    void Awake()
    {
        // Set up the Interact action to listen for U or Gamepad North (Y/Triangle)
        _interactAction = new InputAction("Interact", binding: "<Keyboard>/u");
        _interactAction.AddBinding("<Gamepad>/buttonNorth");
    }

    void OnEnable() { _interactAction.Enable(); }
    void OnDisable() { _interactAction.Disable(); }

    IEnumerator Start()
    {
        // Find the player and disable their input
        if (GlobalController.Instance != null && GlobalController.Instance.player != null)
        {
            _playerController = GlobalController.Instance.player.GetComponent<PlayerController>();
            if (_playerController != null)
            {
                _playerController._isInputEnabled = false;
            }
        }

        // Wait until the additive HUD scene is fully loaded
        yield return new WaitUntil(() => SceneManager.GetSceneByName("HUD").isLoaded);

        // Find the Canvas inside the HUD scene and hide it
        Scene hudScene = SceneManager.GetSceneByName("HUD");
        if (hudScene.IsValid())
        {
            GameObject[] hudRootObjects = hudScene.GetRootGameObjects();
            foreach (GameObject obj in hudRootObjects)
            {
                _hudCanvas = obj.GetComponentInChildren<Canvas>();
                if (_hudCanvas != null)
                {
                    _hudCanvas.enabled = false; // Hide the HUD
                    break;
                }
            }
        }

        // Ensure the controls overlay is fully visible
        if (overlayCanvasGroup != null)
        {
            overlayCanvasGroup.alpha = 1f;
            overlayCanvasGroup.blocksRaycasts = true;
            overlayCanvasGroup.gameObject.SetActive(true);
        }
    }

    void Update()
    {
        // If the overlay isn't active, don't listen for input
        if (overlayCanvasGroup == null || !overlayCanvasGroup.gameObject.activeSelf) return;

        // Wait for the player to press Interact (U)
        if (_interactAction.WasPressedThisFrame())
        {
            StartCoroutine(DismissOverlay());
        }
    }

    private IEnumerator DismissOverlay()
    {
        // Disable the input listener so they can't trigger this multiple times
        _interactAction.Disable();

        // Fade out the overlay smoothly
        if (overlayCanvasGroup != null)
        {
            overlayCanvasGroup.DOFade(0f, fadeDuration).SetEase(Ease.InOutQuad);
            yield return new WaitForSeconds(fadeDuration);
            overlayCanvasGroup.gameObject.SetActive(false);
        }

        // Show the HUD Canvas again
        if (_hudCanvas != null)
        {
            _hudCanvas.enabled = true;
        }

        // Return control to the player
        if (_playerController != null)
        {
            _playerController._isInputEnabled = true;
        }
    }
}