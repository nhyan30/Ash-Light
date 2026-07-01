using System;
using System.Collections;
using UnityEngine;

public class BossController : EnemyController
{
    [Header("Boss Settings")]
    public BossWall arenaWall; // The wall blocking the exit
    public Shrine shrine;
    public float activationDistance = 7f;
    public float attackDistance = 2.8f;
    public float moveSpeed = 2.5f;
    public float attackCooldown = 2f;
    // Timing
    public float preAttackPause = 0.1f;      // Small pause before raising arm
    public float attackDuration = 1.0f;      // Total animation length
    public float recoveryTime = 0.35f;       // Time after slam before moving again

    private int attackDirection;
    public float activationDelay = 1f; // How long to wait after activation before moving

    [Header("Colors")]
    public Color hurtColor = new Color(1f, 0f, 0f, 0.78f); // Red with alpha

    [Header("VFX")]
    public GameObject fireVFX;

    private bool _isActivated = false;
    private bool _isActivating = false;
    private bool _isAttacking = false;
    private float _lastAttackTime;
    private Coroutine _hurtRoutine;

    private Transform _playerTransform;
    private Transform _transform;
    private Rigidbody2D _rigidbody;
    private Collider2D _collider;
    private Collider2D _playerCollider; // Reference to player's collider
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;

    void Start()
    {
        _playerTransform = GlobalController.Instance.player.GetComponent<Transform>();
        _playerCollider = GlobalController.Instance.player.GetComponent<Collider2D>(); // Get player collider
        _transform = GetComponent<Transform>();
        _rigidbody = GetComponent<Rigidbody2D>();
        _collider = GetComponent<Collider2D>();
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();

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

        // Make the player pass through the boss when it's not attacking
        if (_collider != null && _playerCollider != null)
        {
            bool shouldIgnore = !_isAttacking;
            if (Physics2D.GetIgnoreCollision(_collider, _playerCollider) != shouldIgnore)
                Physics2D.IgnoreCollision(_collider, _playerCollider, shouldIgnore);
        }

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

    // Hides the base OnCollisionEnter2D. 
    // The boss's collider will still keep it on the ground, but it WON'T hurt the player on contact anymore!
    private void OnCollisionEnter2D(Collision2D collision) { }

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

        // Stop movement
        _rigidbody.linearVelocity = Vector2.zero;
        _animator.SetBool("isWalking", false);

        // Lock direction
        attackDirection =
            (_playerTransform.position.x > _transform.position.x) ? 1 : -1;

        Vector3 scale = _transform.localScale;
        scale.x = attackDirection;
        _transform.localScale = scale;

        // Small anticipation
        yield return new WaitForSeconds(preAttackPause);

        // Play attack animation
        _animator.SetTrigger("Attack");

        // Wait until animation finishes
        yield return new WaitForSeconds(attackDuration);

        // Recovery
        yield return new WaitForSeconds(recoveryTime);

        _isAttacking = false;
    }

    public void AttackImpact()
    {
        DealAttackDamage();

        // Optional camera shake
        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.Shake(0.12f, 0.2f);
        }

        // Optional impact particles
        // Instantiate(slamDustPrefab, transform.position, Quaternion.identity);
    }

    private void DealAttackDamage()
    {
        // Direction the boss is facing
        float facingX = attackDirection;

        // Create a hitbox 1.5 units in front of the boss
        Vector2 boxCenter = (Vector2)_transform.position + new Vector2(facingX * 1.5f, 0);
        Vector2 boxSize = new Vector2(4f, 4f);

        // Check if the player is inside this hitbox
        Collider2D hit = Physics2D.OverlapBox(boxCenter, boxSize, 0, LayerMask.GetMask("Player"));
        if (hit != null)
        {
            PlayerController player = hit.GetComponent<PlayerController>();
            if (player != null)
            {
                player.hurt(damageToPlayer);
            }
        }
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

        // Start the code-based hurt flash
        if (_hurtRoutine != null) StopCoroutine(_hurtRoutine);
        _hurtRoutine = StartCoroutine(HurtFlashRoutine());
    }

    private IEnumerator HurtFlashRoutine()
    {
        _spriteRenderer.color = hurtColor;
        yield return new WaitForSeconds(0.1f); // Stay red for 0.1 seconds

        // Fade back to white over 0.2 seconds
        float elapsed = 0f;
        float duration = 0.2f;
        while (elapsed < duration)
        {
            _spriteRenderer.color = Color.Lerp(hurtColor, Color.white, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        _spriteRenderer.color = Color.white;
    }

    protected override void die()
    {
        SpawnSoulParticles();

        _animator.SetTrigger("Dead");
        StartCoroutine(FadeToDeadAlpha());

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
            box.size = new Vector2(box.size.x, 2.5f);
        }

        if (arenaWall != null)
            arenaWall.DestroyWall();

        if (shrine != null)
            shrine.ActivateShrine();
    }

    private IEnumerator FadeToDeadAlpha()
    {
        float duration = 0.3f;
        float elapsed = 0f;

        Color startColor = _spriteRenderer.color;
        Color targetColor = startColor;
        targetColor.a = 0.8f;

        while (elapsed < duration)
        {
            _spriteRenderer.color = Color.Lerp(startColor, targetColor, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        _spriteRenderer.color = targetColor;
    }

    private void OnDrawGizmosSelected()
    {
        float facing = attackDirection == 0 ? 1 : attackDirection;

        Vector2 center =
            (Vector2)transform.position +
            Vector2.right * facing * 1.5f;

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(center, new Vector2(4f, 4f));
    }
}