using System.Collections;
using TMPro;
using UnityEngine;
using RTLTMPro;
using DG.Tweening;
using UnityEngine.Events;

// Data structure for the Lamp's dialogue lines
[System.Serializable]
public class DialogueLine
{
    public string englishText;
    public string arabicText;
}

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [Header("UI References")]
    public CanvasGroup dialogueCanvasGroup;       // The background panel's CanvasGroup
    public TextMeshProUGUI englishText;           // UI Text for English
    public RTLTextMeshPro arabicText;             // UI Text for Arabic
    public TextMeshProUGUI continuePrompt;        // "Press U to continue" text

    [Header("HUD References")]
    public CanvasGroup healthHudCanvasGroup;      // The health HUD's CanvasGroup

    [Header("Fade Settings")]
    public float fadeDuration = 0.5f;

    [Header("Typewriter Settings")]
    public float typingSpeed = 0.04f;

    private DialogueLine[] _currentLines;
    private int _currentLineIndex;
    private bool _isTyping = false;
    private string _currentEnglishLine = "";
    private string _currentArabicLine = "";

    public bool isDialogueActive = false;

    private PlayerController _playerController;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        _playerController = GlobalController.Instance.player.GetComponent<PlayerController>();

        // Ensure dialogue starts fully hidden and non-interactable
        dialogueCanvasGroup.alpha = 0f;
        dialogueCanvasGroup.interactable = false;
        dialogueCanvasGroup.blocksRaycasts = false;
        continuePrompt.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!isDialogueActive) return;

        // Listen for U key to advance or skip
        if (Input.GetKeyDown(KeyCode.U))
        {
            if (_isTyping)
            {
                // Skip typing animation and show full line instantly
                //StopAllCoroutines();
                englishText.text = _currentEnglishLine;
                arabicText.SetText(_currentArabicLine);
                _isTyping = false;
                continuePrompt.gameObject.SetActive(true);
            }
            else
            {
                // Advance to next line
                _currentLineIndex++;
                if (_currentLineIndex < _currentLines.Length)
                {
                    StartCoroutine(DisplayLine(_currentLines[_currentLineIndex]));
                }
                else
                {
                    EndDialogue();
                }
            }
        }
    }

    public void StartDialogue(DialogueLine[] lines)
    {
        _currentLines = lines;
        _currentLineIndex = 0;
        isDialogueActive = true;

        // Freeze player movement
        _playerController._isInputEnabled = false;


        // Fade In Dialogue, Fade Out Health HUD
        Fade(dialogueCanvasGroup, true);
        Fade(healthHudCanvasGroup, false);

        StartCoroutine(DisplayLine(_currentLines[_currentLineIndex]));
    }

    private IEnumerator DisplayLine(DialogueLine line)
    {
        _isTyping = true;
        continuePrompt.gameObject.SetActive(false);

        englishText.text = "";
        arabicText.text = "";

        _currentEnglishLine = line.englishText;
        _currentArabicLine = line.arabicText;

        int enIdx = 0;
        int arIdx = 0;

        string currentEnglish = "";
        string currentArabic = "";

        while (enIdx < _currentEnglishLine.Length || arIdx < _currentArabicLine.Length)
        {
            // English typing
            if (enIdx < _currentEnglishLine.Length)
            {
                currentEnglish += _currentEnglishLine[enIdx];
                englishText.text = currentEnglish;
                enIdx++;
            }

            // Arabic typing
            if (arIdx < _currentArabicLine.Length)
            {
                currentArabic += _currentArabicLine[arIdx];
                arabicText.SetText(currentArabic);
                arIdx++;
            }

            yield return new WaitForSeconds(typingSpeed);
        }

        _isTyping = false;
        continuePrompt.gameObject.SetActive(true);
    }

    private void EndDialogue()
    {
        isDialogueActive = false;

        // Unfreeze player
        _playerController._isInputEnabled = true;

        // Fade Out Dialogue, Fade In Health HUD
        Fade(dialogueCanvasGroup, false);
        Fade(healthHudCanvasGroup, true);
    }

    public void Fade(CanvasGroup canvasGroup, bool visible, UnityAction callback = null)
    {
        canvasGroup.blocksRaycasts = false;
        canvasGroup.interactable = false;

        canvasGroup.DOFade(visible ? 1 : 0, fadeDuration).SetEase(Ease.InOutQuad)
            .OnComplete(() =>
            {
                if (visible)
                {
                    canvasGroup.blocksRaycasts = true;
                    canvasGroup.interactable = true;
                }
                callback?.Invoke();
            });
    }
}