using UnityEngine;

public abstract class EnemyController : MonoBehaviour
{
    public int health;
    public float detectDistance;
    public int damageToPlayer;

    public Vector2 hurtRecoil;
    public float hurtRecoilTime;
    public Vector2 deathForce;
    public float destroyDelay;

    [Header("XP/Soul Particles")]
    public GameObject soulParticlePrefab;

    protected State _currentState;
    protected float _playerEnemyDistance;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        string layerName = LayerMask.LayerToName(collision.collider.gameObject.layer);

        if (layerName == "Player")
        {
            PlayerController playerController = collision.collider.GetComponent<PlayerController>();
            playerController.hurt(damageToPlayer);
        }
    }

    public float playerEnemyDistance()
    {
        return _playerEnemyDistance;
    }

    public abstract float behaveInterval();

    public abstract void hurt(int damage);

    protected abstract void die();

    protected void SpawnSoulParticles()
    {
        if (soulParticlePrefab != null && GlobalController.Instance != null)
        {
            PlayerController player = GlobalController.Instance.player.GetComponent<PlayerController>();
            if (player == null) return;

            // Target the axe if assigned, otherwise target the player's center
            Transform target = player.axeTransform != null ? player.axeTransform : player.transform;

            GameObject soulObj = Instantiate(soulParticlePrefab, transform.position, Quaternion.identity);
            HomingParticles homing = soulObj.GetComponent<HomingParticles>();
            if (homing != null) homing.target = target;
        }
    }

    public abstract class State
    {
        public abstract bool checkValid(EnemyController enemyController);
        public abstract void Execute(EnemyController enemyController);
    }
}