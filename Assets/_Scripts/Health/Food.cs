using System.Collections;
using UnityEngine;

public class Food : MonoBehaviour
{
    [Header("Spawn")]
    public float enableDelay = 0.5f;

    private Collider2D _collider;
    private Rigidbody2D _rigidbody;
    private bool _isCollected;
    private bool _hasLanded;
    private bool _canCollect;

    void Start()
    {
        _collider = GetComponent<Collider2D>();
        _rigidbody = GetComponent<Rigidbody2D>();
        _isCollected = false;
        _hasLanded = false;
        _canCollect = false;

        StartCoroutine(enableCoroutine());
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        string layerName = LayerMask.LayerToName(collision.collider.gameObject.layer);

        if (layerName == "Platform")
        {
            if (!_hasLanded)
            {
                _hasLanded = true;
                _rigidbody.gravityScale = 0;
                _rigidbody.linearVelocity = Vector2.zero;
                _rigidbody.isKinematic = true; // Prevent player from pushing it
            }
        }
        else if (layerName == "Player")
        {
            TryCollect(collision.collider.GetComponent<PlayerController>());
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        // In case it spawns exactly on the player and Enter is missed
        if (LayerMask.LayerToName(collision.collider.gameObject.layer) == "Player")
        {
            TryCollect(collision.collider.GetComponent<PlayerController>());
        }
    }

    private void TryCollect(PlayerController player)
    {
        if (!_canCollect || _isCollected) return;
        _isCollected = true;
        player.CollectFood();
        Destroy(gameObject);
    }

    private IEnumerator enableCoroutine()
    {
        yield return new WaitForSeconds(enableDelay);
        _canCollect = true;
    }
}