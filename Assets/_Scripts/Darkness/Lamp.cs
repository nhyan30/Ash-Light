using UnityEngine;

public class Lamp : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float interactRadius = 2f;
    public GameObject interactText;
    public DialogueLine[] dialogueLines;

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
        if (DialogueManager.Instance != null && DialogueManager.Instance.isDialogueActive) return;

        float distance = Vector2.Distance(transform.position, _playerTransform.position);

        // Check if the player has enough charge to pay the lightCost
        if (distance <= interactRadius && _playerController.lightCharge >= _playerController.lightCost)
        {
            _playerController.nearbyLamp = this;
            if (interactText != null && !interactText.activeSelf)
                interactText.SetActive(true);
        }
        else
        {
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