using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // Required for TextMeshProUGUI
using DG.Tweening; // Required for DOTween

public class Shrine : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float interactRadius = 2f;

    [Header("Visuals")]
    [Tooltip("Shown when shrine has not yet been approached (e.g. dim statue).")]
    public GameObject inactiveVisual;
    [Tooltip("Shown when shrine is active (e.g. statue + fire particles).")]
    public GameObject activeVisual;

    [Header("Dialogue")]
    public DialogueLine[] dialogueLines;
    public string creditsSceneName = "Credits";

    private Transform _playerTransform;
    private PlayerController _playerController;
    private bool _isActive = false;
    private bool _triggered = false;
    private bool _playerInRange = false;

    // HUD Prompt References
    private CanvasGroup _promptCanvasGroup;
    private TextMeshProUGUI _promptText;
    private DarknessPrompt _darknessPrompt;

    void Start()
    {
        _playerTransform = GlobalController.Instance.player.transform;
        _playerController = _playerTransform.GetComponent<PlayerController>();

        if (inactiveVisual != null) inactiveVisual.SetActive(true);
        if (activeVisual != null) activeVisual.SetActive(false);

        // Find the HUD Prompt dynamically
        GameObject promptObj = GameObject.Find("LightPromptUI");
        if (promptObj != null)
        {
            _promptCanvasGroup = promptObj.GetComponent<CanvasGroup>();
            _promptText = promptObj.GetComponentInChildren<TextMeshProUGUI>();
        }

        _darknessPrompt = _playerTransform.GetComponent<DarknessPrompt>();
    }

    void Update()
    {
        // Don't run proximity logic while dialogue is open or after we've triggered the end
        if (DialogueManager.Instance != null && DialogueManager.Instance.isDialogueActive) return;
        if (_triggered) return;

        float distance = Vector2.Distance(transform.position, _playerTransform.position);
        bool inRange = distance <= interactRadius;

        // Activate (light the fire) when player gets close
        if (inRange && !_isActive)
            ActivateShrine();
        // Deactivate (turn off fire) if player walks away
        else if (!inRange && _isActive)
            DeactivateShrine();

        // Show/hide interact prompt
        if (inRange != _playerInRange)
        {
            _playerInRange = inRange;

            // Register/unregister with the player so its U key can interact with us
            if (inRange)
                _playerController.nearbyShrine = this;
            else if (_playerController.nearbyShrine == this)
                _playerController.nearbyShrine = null;

            UpdatePromptUI(inRange);
        }
    }

    public void ActivateShrine()
    {
        _isActive = true;
        if (inactiveVisual != null) inactiveVisual.SetActive(false);
        if (activeVisual != null) activeVisual.SetActive(true);
    }

    private void DeactivateShrine()
    {
        _isActive = false;
        if (inactiveVisual != null) inactiveVisual.SetActive(true);
        if (activeVisual != null) activeVisual.SetActive(false);
    }

    private void UpdatePromptUI(bool show)
    {
        // Tell the DarknessPrompt script to stop overriding our prompt
        if (_darknessPrompt != null)
            _darknessPrompt.ForceHide = show;

        if (_promptCanvasGroup != null)
        {
            _promptCanvasGroup.DOKill(); // Stop any ongoing fades

            if (show)
            {
                if (_promptText != null) _promptText.text = "Interact";
                _promptCanvasGroup.alpha = 1f; // Show immediately
            }
            else
            {
                _promptCanvasGroup.alpha = 0f; // Hide immediately
            }
        }
    }

    public bool CanInteract()
    {
        return _isActive && !_triggered;
    }

    public void Interact()
    {
        if (!CanInteract()) return;
        _triggered = true;

        // Hide the prompt immediately upon interaction
        UpdatePromptUI(false);

        if (DialogueManager.Instance != null && dialogueLines != null && dialogueLines.Length > 0)
        {
            DialogueManager.Instance.StartDialogue(dialogueLines);
            StartCoroutine(WaitForDialogueThenLoadCredits());
        }
        else
        {
            SceneManager.LoadScene(creditsSceneName);
        }
    }

    private IEnumerator WaitForDialogueThenLoadCredits()
    {
        // Wait for dialogue to actually start
        float timeout = 2f;
        float t = 0f;
        while (DialogueManager.Instance != null && !DialogueManager.Instance.isDialogueActive && t < timeout)
        {
            t += Time.deltaTime;
            yield return null;
        }

        // Wait until the player finishes advancing the dialogue
        while (DialogueManager.Instance != null && DialogueManager.Instance.isDialogueActive)
            yield return null;

        // Brief breath before transitioning
        yield return new WaitForSeconds(0.5f);

        SceneManager.LoadScene(creditsSceneName);
    }
}