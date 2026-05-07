using System.Collections;
using UnityEngine;

public class Food : MonoBehaviour
{
    [Header("Healing")]
    public int healAmount = 1;

    [Header("Spawn")]
    public float enableDelay = 0.5f;   // prevents instant self-collect

    private Transform _transform;
    private Vector3 _basePosition;
    private Collider2D _collider;
    private bool _isCollected;

    void Start()
    {
        _transform = GetComponent<Transform>();
        _basePosition = _transform.position;
        _collider = GetComponent<Collider2D>();
        _isCollected = false;

        // collider starts disabled so it doesn't instantly collect
        // if the player is standing at the spawn point
        _collider.enabled = false;
        StartCoroutine(enableCoroutine());
    }

    void Update()
    {
        if (_isCollected) return;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_isCollected) return;

        if (LayerMask.LayerToName(other.gameObject.layer) != "Player") return;

        PlayerController player = other.GetComponent<PlayerController>();

        // don't collect if already at full health
        if (player.health >= player.maxHealth) return;

        _isCollected = true;
        player.heal(healAmount);
        Destroy(gameObject);
    }

    private IEnumerator enableCoroutine()
    {
        yield return new WaitForSeconds(enableDelay);
        _collider.enabled = true;
    }
}