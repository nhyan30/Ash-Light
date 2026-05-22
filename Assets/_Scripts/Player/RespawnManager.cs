using UnityEngine;
using UnityEngine.SceneManagement;

public class RespawnManager : MonoBehaviour
{
    public static RespawnManager Instance { get; private set; }

    private Vector3 _checkpointPosition;
    private int _checkpointHealth;
    private float _checkpointCharge;
    private bool _hasCheckpoint = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        // Default checkpoint = player's starting position/health/charge
        GameObject player = GlobalController.Instance?.player;
        if (player != null && !_hasCheckpoint)
        {
            PlayerController pc = player.GetComponent<PlayerController>();
            SaveCheckpoint(player.transform.position, pc.health, pc.lightCharge);
        }
    }

    /// <summary>
    /// Saves a checkpoint the player will respawn at.
    /// </summary>
    public void SaveCheckpoint(Vector3 position, int health, float charge)
    {
        _checkpointPosition = position;
        _checkpointHealth = health;
        _checkpointCharge = charge;
        _hasCheckpoint = true;
    }

    /// <summary>
    /// Called after the death animation finishes.
    /// Teleports the player back and restores saved state.
    /// </summary>
    public void RespawnPlayer()
    {
        if (!_hasCheckpoint)
        {
            // No checkpoint yet – fall back to full scene restart
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }

        PlayerController player = GlobalController.Instance.player.GetComponent<PlayerController>();
        player.Respawn(_checkpointPosition, _checkpointHealth, _checkpointCharge);
    }
}