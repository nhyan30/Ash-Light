using System;
using System.Collections;
using UnityEngine;

public class BossController : EnemyController
{
    [Header("Boss Settings")]
    public float activationDistance = 10f;
    public float attackDistance = 2.5f;
    public float moveSpeed = 2f;
    public float attackCooldown = 2f;
    public float attackDuration = 1.2f; // How long the attack animation lasts before boss can move again

    private bool _isActivated = false;
    private bool _isAttacking = false;
    private float _lastAttackTime;

    private Transform _playerTransform;
    private Transform _transform;
    private Rigidbody2D _rigidbody;
    private Collider2D _collider;
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;

    void Start()
    {
        _playerTransform = GlobalController.Instance.player.GetComponent<Transform>();
        _transform = GetComponent<Transform>();
        _rigidbody = GetComponent<Rigidbody2D>();
        _collider = GetComponent<Collider2D>();
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();

        // Allow attacking immediately if the player is already in range upon activation
        _lastAttackTime = -attackCooldown;

        // Start in the inactive state
        _animator.SetBool("isInactive", true);
    }

    void Update()
    {
        if (health <= 0) return;

        float distance = Vector2.Distance(_transform.position, _playerTransform.position);

        // Wait for player to approach
        if (!_isActivated)
        {
            if (distance <= activationDistance)
            {
                ActivateBoss();
            }
            return;
        }

        // Don't move or change states while attacking
        if (_isAttacking) return;

        // Face the player
        float direction = _playerTransform.position.x - _transform.position.x;
        if (Mathf.Abs(direction) > 0.1f)
        {
            Vector3 newScale = _transform.localScale;
            newScale.x = direction > 0 ? 1 : -1; // Assumes sprite faces right by default
            _transform.localScale = newScale;
        }

        // Behavior: Attack if close, Walk if far
        if (distance <= attackDistance)
        {
            if (Time.time - _lastAttackTime >= attackCooldown)
            {
                StartCoroutine(AttackRoutine());
            }
            else
            {
                // Idle while waiting for cooldown
                _rigidbody.linearVelocity = new Vector2(0, _rigidbody.linearVelocity.y);
                _animator.SetBool("isWalking", false);
            }
        }
        else
        {
            // Walk towards player
            _rigidbody.linearVelocity = new Vector2(Mathf.Sign(direction) * moveSpeed, _rigidbody.linearVelocity.y);
            _animator.SetBool("isWalking", true);
        }
    }

    private void ActivateBoss()
    {
        _isActivated = true;
        _animator.SetBool("isInactive", false);
        _animator.SetTrigger("Activate");
    }

    private IEnumerator AttackRoutine()
    {
        _isAttacking = true;
        _lastAttackTime = Time.time;

        // Stop moving during attack
        _rigidbody.linearVelocity = new Vector2(0, _rigidbody.linearVelocity.y);
        _animator.SetBool("isWalking", false);
        _animator.SetTrigger("Attack");

        // Wait for the attack animation to finish
        yield return new WaitForSeconds(attackDuration);

        _isAttacking = false;
    }

    public override float behaveInterval()
    {
        return attackCooldown;
    }

    public override void hurt(int damage)
    {
        if (health <= 0) return;

        health = Math.Max(health - damage, 0);

        if (health == 0)
        {
            die();
            return;
        }

        // Play getting hit animation
        _animator.SetTrigger("Hit");
    }

    protected override void die()
    {
        _animator.SetTrigger("Dead");
        _rigidbody.linearVelocity = Vector2.zero;
        _collider.offset = Vector2.zero;

        // Change layer so the player can walk through the corpse without taking damage
        gameObject.layer = LayerMask.NameToLayer("Decoration");

        StartCoroutine(DeathCoroutine());
    }

    private IEnumerator DeathCoroutine()
    {
        // Wait for the death animation to play out
        // destroyDelay is inherited from EnemyController
        yield return new WaitForSeconds(destroyDelay);

        // Fade out the sprite before destroying
        float fadeTime = 1f;
        float elapsed = 0f;
        while (elapsed < fadeTime)
        {
            if (_spriteRenderer != null)
            {
                Color c = _spriteRenderer.color;
                c.a = 1f - (elapsed / fadeTime);
                _spriteRenderer.color = c;
            }
            elapsed += Time.deltaTime;
            yield return null;
        }
        //Destroy(gameObject);
    }
}