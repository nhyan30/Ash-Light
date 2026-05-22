using UnityEngine;
using UnityEngine.SceneManagement;

public class RespawnManager : MonoBehaviour
{
    public static RespawnManager Instance { get; private set; }

    private Vector3 _checkpointPosition;
    private int _checkpointHealth;
    private float _checkpointCharge;
    private bool _hasCheckpoint = false;

    // ── NEW: health & charge the player had right before the killing blow ──
    private int _preDeathHealth;
    private float _preDeathCharge;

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
        GameObject player = GlobalController.Instance?.player;
        if (player != null && !_hasCheckpoint)
        {
            PlayerController pc = player.GetComponent<PlayerController>();
            SaveCheckpoint(player.transform.position, pc.health, pc.lightCharge);

            // Also initialise pre-death state so the very first death works
            _preDeathHealth = pc.health;
            _preDeathCharge = pc.lightCharge;
        }
    }

    /// <summary>
    /// Saves a checkpoint position (from Checkpoint triggers / Lamps).
    /// </summary>
    public void SaveCheckpoint(Vector3 position, int health, float charge)
    {
        _checkpointPosition = position;
        _checkpointHealth = health;
        _checkpointCharge = charge;
        _hasCheckpoint = true;
    }

    /// <summary>
    /// Called right BEFORE damage is applied so we always know
    /// the player's last alive health and charge.
    /// </summary>
    public void SavePreDeathState(int health, float charge)
    {
        _preDeathHealth = health;
        _preDeathCharge = charge;
    }

    /// <summary>
    /// Called after the death animation finishes.
    /// Respawns at the checkpoint position but with the
    /// health & charge the player had right before dying.
    /// </summary>
    public void RespawnPlayer()
    {
        if (!_hasCheckpoint)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }

        PlayerController player = GlobalController.Instance.player.GetComponent<PlayerController>();

        // Use _checkpointPosition for WHERE, but _preDeathHealth / _preDeathCharge for STATS
        player.Respawn(_checkpointPosition, _preDeathHealth, _preDeathCharge);
    }
}