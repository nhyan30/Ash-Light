using System.Collections;
using TMPro;
using UnityEngine;
using RTLTMPro;
using DG.Tweening;
using UnityEngine.Events;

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
    public CanvasGroup dialogueCanvasGroup;
    public TextMeshProUGUI englishText;
    public RTLTextMeshPro arabicText;
    public TextMeshProUGUI continuePrompt;

    [Header("HUD References")]
    public CanvasGroup healthHudCanvasGroup;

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

        dialogueCanvasGroup.alpha = 0f;
        dialogueCanvasGroup.interactable = false;
        dialogueCanvasGroup.blocksRaycasts = false;
        continuePrompt.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!isDialogueActive) return;

        // Read Interact action directly from PlayerController
        if (_playerController.interactAction.WasPressedThisFrame())
        {
            if (_isTyping)
            {
                englishText.text = _currentEnglishLine;
                arabicText.SetText(_currentArabicLine);
                _isTyping = false;
                continuePrompt.gameObject.SetActive(true);
            }
            else
            {
                _currentLineIndex++;
                if (_currentLineIndex < _currentLines.Length)
                    StartCoroutine(DisplayLine(_currentLines[_currentLineIndex]));
                else
                    EndDialogue();
            }
        }
    }

    public void StartDialogue(DialogueLine[] lines)
    {
        _currentLines = lines;
        _currentLineIndex = 0;
        isDialogueActive = true;

        _playerController._isInputEnabled = false;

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
            if (enIdx < _currentEnglishLine.Length) { currentEnglish += _currentEnglishLine[enIdx]; englishText.text = currentEnglish; enIdx++; }
            if (arIdx < _currentArabicLine.Length) { currentArabic += _currentArabicLine[arIdx]; arabicText.SetText(currentArabic); arIdx++; }
            yield return new WaitForSeconds(typingSpeed);
        }

        _isTyping = false;
        continuePrompt.gameObject.SetActive(true);
    }

    private void EndDialogue()
    {
        isDialogueActive = false;
        _playerController._isInputEnabled = true;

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
                if (visible) { canvasGroup.blocksRaycasts = true; canvasGroup.interactable = true; }
                callback?.Invoke();
            });
    }
}