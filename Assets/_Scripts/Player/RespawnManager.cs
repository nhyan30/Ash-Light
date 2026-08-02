using UnityEngine;
using UnityEngine.SceneManagement;

public class RespawnManager : MonoBehaviour
{
    public static RespawnManager Instance { get; private set; }

    private Vector3 _checkpointPosition;
    private int _checkpointHealth;
    private float _checkpointCharge;
    private bool _hasCheckpoint = false;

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
            _preDeathHealth = pc.health;
            _preDeathCharge = pc.lightCharge;
        }
    }

    public void SaveCheckpoint(Vector3 position, int health, float charge)
    {
        _checkpointPosition = position;
        _checkpointHealth = health;
        _checkpointCharge = charge;
        _hasCheckpoint = true;
    }

    public void SavePreDeathState(int health, float charge)
    {
        _preDeathHealth = health;
        _preDeathCharge = charge;
    }

    public void RespawnPlayer()
    {
        if (!_hasCheckpoint)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }

        PlayerController player = GlobalController.Instance.player.GetComponent<PlayerController>();

        // If the player died with less than 2 health, give them 2 health on respawn
        int respawnHealth = _preDeathHealth;
        if (respawnHealth < 2)
        {
            respawnHealth = 2;
        }

        player.Respawn(_checkpointPosition, respawnHealth, _preDeathCharge);

        // ── NEW: reset all unstable platforms so the player can try again ──
        ResetAllUnstablePlatforms();
    }

    /// <summary>
    /// Finds every UnstablePlatform in the scene (including deactivated ones)
    /// and restores them to their intact state.
    /// </summary>
    private void ResetAllUnstablePlatforms()
    {
        // The 'true' argument includes platforms on inactive GameObjects
        UnstablePlatform[] platforms = FindObjectsOfType<UnstablePlatform>(true);
        foreach (UnstablePlatform platform in platforms)
        {
            platform.ResetPlatform();
        }
    }
}