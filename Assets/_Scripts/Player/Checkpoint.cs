using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [Header("Respawn")]
    [Tooltip("Offset from this object's position for the exact spawn point.")]
    public Vector3 respawnOffset = Vector3.zero;

    [Header("Behaviour")]
    [Tooltip("If true, this checkpoint only activates once.")]
    public bool saveOnce = false;

    private bool _hasBeenActivated = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (LayerMask.LayerToName(other.gameObject.layer) != "Player") return;
        if (saveOnce && _hasBeenActivated) return;

        PlayerController player = other.GetComponent<PlayerController>();

        RespawnManager.Instance.SaveCheckpoint(
            transform.position + respawnOffset,
            player.health,
            player.lightCharge
        );

        _hasBeenActivated = true;
    }

    // Draw the respawn point in the editor
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position + respawnOffset, 0.3f);
        Gizmos.DrawLine(transform.position, transform.position + respawnOffset);
    }
}