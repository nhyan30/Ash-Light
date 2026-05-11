using UnityEngine;

public class Lamp : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float interactRadius = 2f;
    public GameObject interactText; // Drag your "Interact" Text/Sprite here
    public DialogueLine[] dialogueLines; // Set your English/Arabic texts here

    private Transform _playerTransform;
    private PlayerController _playerController;

    void Start()
    {
        _playerTransform = GlobalController.Instance.player.transform;
        _playerController = _playerTransform.GetComponent<PlayerController>();

        if (interactText != null)
            interactText.SetActive(false);
    }

    void Update()
    {
        // Don't update proximity text if the dialogue is already playing
        if (DialogueManager.Instance != null && DialogueManager.Instance.isDialogueActive) return;

        float distance = Vector2.Distance(transform.position, _playerTransform.position);

        // Check if player is close enough AND has full light charge
        if (distance <= interactRadius && _playerController.lightCharge >= _playerController.maxLightCharge)
        {
            _playerController.nearbyLamp = this;
            if (interactText != null && !interactText.activeSelf)
                interactText.SetActive(true);
        }
        else
        {
            // Un-register if player walks away
            if (_playerController.nearbyLamp == this)
            {
                _playerController.nearbyLamp = null;
            }
            if (interactText != null && interactText.activeSelf)
                interactText.SetActive(false);
        }
    }

    public void HideInteractText()
    {
        if (interactText != null)
            interactText.SetActive(false);
    }
}