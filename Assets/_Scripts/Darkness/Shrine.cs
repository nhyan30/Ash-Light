using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using DG.Tweening;

public class Shrine : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float interactRadius = 2f;

    [Header("Visuals")]
    [Tooltip("Shown when shrine has not yet been approached (e.g. dim statue).")]
    public GameObject inactiveVisual;
    [Tooltip("Shown when shrine is active (e.g. statue + fire particles).")]
    public GameObject activeVisual;

    [Header("Boss Level Settings")]
    [Tooltip("If true, the shrine will remain visually inactive until the homing particles ignite it.")]
    public bool waitForParticlesToActivate = false;

    [Header("Dialogue")]
    public DialogueLine[] dialogueLines;
    public string creditsSceneName = "Credits";

    private Transform _playerTransform;
    private PlayerController _playerController;
    private bool _isActive = false;
    private bool _triggered = false;
    private bool _playerInRange = false;

    private CanvasGroup _promptCanvasGroup;
    private TextMeshProUGUI _promptText;
    private DarknessPrompt _darknessPrompt;

    void Start()
    {
        _playerTransform = GlobalController.Instance.player.transform;
        _playerController = _playerTransform.GetComponent<PlayerController>();

        if (inactiveVisual != null) inactiveVisual.SetActive(true);
        if (activeVisual != null) activeVisual.SetActive(false);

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
        if (DialogueManager.Instance != null && DialogueManager.Instance.isDialogueActive) return;
        if (_triggered) return;

        float distance = Vector2.Distance(transform.position, _playerTransform.position);
        bool inRange = distance <= interactRadius;

        if (!waitForParticlesToActivate)
        {
            if (inRange && !_isActive)
                ActivateShrine();
            else if (!inRange && _isActive)
                DeactivateShrine();
        }

        if (inRange != _playerInRange)
        {
            _playerInRange = inRange;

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

        if (!waitForParticlesToActivate)
        {
            IgniteVisuals();
        }
    }

    public void IgniteVisuals()
    {
        if (inactiveVisual != null) inactiveVisual.SetActive(false);
        if (activeVisual != null) activeVisual.SetActive(true);
    }

    private void DeactivateShrine()
    {
        _isActive = false;
        if (!waitForParticlesToActivate)
        {
            if (inactiveVisual != null) inactiveVisual.SetActive(true);
            if (activeVisual != null) activeVisual.SetActive(false);
        }
    }

    public void StartActivationSequence()
    {
        _triggered = true;
        UpdatePromptUI(false);
    }

    private void UpdatePromptUI(bool show)
    {
        if (_darknessPrompt != null)
            _darknessPrompt.ForceHide = show;

        if (_promptCanvasGroup != null)
        {
            _promptCanvasGroup.DOKill();

            if (show)
            {
                if (_promptText != null) _promptText.text = "Interact";
                _promptCanvasGroup.alpha = 1f;
            }
            else
            {
                _promptCanvasGroup.alpha = 0f;
            }
        }
    }

    public bool CanInteract()
    {
        return _isActive && !_triggered;
    }

    public void Interact()
    {
        // Removed the CanInteract check here because StartActivationSequence already sets _triggered to true.
        // The PlayerController already verifies CanInteract() before starting the sequence.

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
        float timeout = 2f;
        float t = 0f;
        while (DialogueManager.Instance != null && !DialogueManager.Instance.isDialogueActive && t < timeout)
        {
            t += Time.deltaTime;
            yield return null;
        }

        while (DialogueManager.Instance != null && DialogueManager.Instance.isDialogueActive)
            yield return null;

        yield return new WaitForSeconds(0.5f);

        SceneManager.LoadScene(creditsSceneName);
    }
}