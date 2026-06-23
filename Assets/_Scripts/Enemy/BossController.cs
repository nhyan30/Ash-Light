using System;
using System.Collections;
using UnityEngine;

public class BossController : EnemyController
{
    [Header("Boss Settings")]
    public BossWall arenaWall;          // The wall blocking the exit
    public Shrine shrine;               // Changed from Shrine to EndShrine
    public float activationDistance = 10f;
    public float attackDistance = 2.5f;
    public float moveSpeed = 2f;
    public float attackCooldown = 2f;
    public float attackDuration = 1.2f; // How long the attack animation lasts before boss can move again
    public float activationDelay = 1f;  // How long to wait after activation before moving

    [Header("VFX")]
    public GameObject fireVFX; // Assign your Particle System child object here

    private bool _isActivated = false;
    private bool _isActivating = false; // New flag for the 1-second delay
    private bool _isAttacking = false;
    private float _lastAttackTime;

    private Transform _playerTransform;
    private Transform _transform;
    private Rigidbody2D _rigidbody;
    private Collider2D _collider;
    private Animator _animator;

    void Start()
    {
        _playerTransform = GlobalController.Instance.player.GetComponent<Transform>();
        _transform = GetComponent<Transform>();
        _rigidbody = GetComponent<Rigidbody2D>();
        _collider = GetComponent<Collider2D>();
        _animator = GetComponent<Animator>();

        // Allow attacking immediately if the player is already in range upon activation
        _lastAttackTime = -attackCooldown;

        // Start in the inactive state
        _animator.SetBool("isInactive", true);

        // Ensure VFX is off at start
        if (fireVFX != null)
            fireVFX.SetActive(false);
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

        // Wait for the 1-second activation delay before allowing movement
        if (_isActivating) return;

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
        _isActivating = true; // Start the delay
        _animator.SetBool("isInactive", false);
        _animator.SetTrigger("Activate");

        // Turn on the fire VFX immediately
        if (fireVFX != null)
            fireVFX.SetActive(true);

        StartCoroutine(ActivationDelayRoutine());
    }

    private IEnumerator ActivationDelayRoutine()
    {
        // Wait for 1 second before the boss can move
        yield return new WaitForSeconds(activationDelay);
        _isActivating = false;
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
        SpawnSoulParticles();
        _animator.SetTrigger("Dead");
        _rigidbody.linearVelocity = Vector2.zero;

        // Change layer so the player can walk through the corpse without taking damage
        gameObject.layer = LayerMask.NameToLayer("Decoration");

        // Turn off the fire VFX
        if (fireVFX != null)
            fireVFX.SetActive(false);

        // Zero out the collider offset and size so the boss lands properly
        if (_collider is BoxCollider2D box)
        {
            box.offset = Vector2.zero;
        }

        // --- NEW: Destroy the wall blocking the exit ---
        if (arenaWall != null)
            arenaWall.DestroyWall();

        // --- NEW: Activate the End Shrine so the player can interact with it ---
        if (shrine != null)
            shrine.ActivateShrine();
    }
}