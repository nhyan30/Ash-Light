using System.Collections;
using TMPro;
using UnityEngine;
using RTLTMPro;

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
    public GameObject dialoguePanel;       // The background panel
    public TextMeshProUGUI englishText;               // UI Text for English
    public RTLTextMeshPro arabicText;                // UI Text for Arabic
    public TextMeshProUGUI continuePrompt;            // "Press U to continue" text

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
        dialoguePanel.SetActive(false);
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
                StopAllCoroutines();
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
        _playerController._rigidbody.linearVelocity = Vector2.zero;

        dialoguePanel.SetActive(true);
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

                // Important: use SetText for RTL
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
        dialoguePanel.SetActive(false);

        // Unfreeze player
        _playerController._isInputEnabled = true;
    }
}