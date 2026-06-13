using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Unity.UI.Shaders.Sample;

public class PlayerController : MonoBehaviour
{
    public int health;
    public int maxHealth = 5;
    public float moveSpeed;
    public float jumpSpeed;
    public int jumpLeft;
    public Vector2 climbJumpForce;
    public float fallSpeed;
    public float sprintSpeed;
    public float sprintTime;
    public float sprintInterval;
    public float attackInterval;

    public Color invulnerableColor;
    public Vector2 hurtRecoil;
    public float hurtTime;
    public float hurtRecoverTime;
    public Vector2 deathRecoil;
    public float deathDelay;

    public Vector2 attackUpRecoil;
    public Vector2 attackForwardRecoil;
    public Vector2 attackDownRecoil;

    public GameObject attackUpEffect;
    public GameObject attackForwardEffect;
    public GameObject attackDownEffect;

    [Header("Hit Effect (Hollow Knight Style)")]
    [Tooltip("A prefab that spawns at the exact edge where the nail hits an object. Should point RIGHT by default.")]
    public GameObject hitEffectPrefab;

    [Header("Light Power")]
    [Range(0f, 1f)]
    public float lightCharge = 0f;
    public float maxLightCharge = 1f;
    [Tooltip("How much meter is consumed when using Light Power or interacting with a Lamp.")]
    public float lightCost = 0.3f;
    [Tooltip("How much meter is gained per enemy hit (0.5 means 2 hits = full).")]
    public float chargePerEnemy = 0.5f;
    public float lightCooldown = 1.0f;
    private bool _isLightUsable = true;

    [Header("Interaction")]
    public Lamp nearbyLamp = null;

    [Header("Combat Feel")]
    [Tooltip("How long the game freezes on hit. 0.06 to 0.1 is ideal.")]
    public float hitStopDuration = 0.06f;
    [Tooltip("How long the screen shakes after the freeze.")]
    public float shakeDuration = 0.1f;
    [Tooltip("How violently the screen shakes.")]
    public float shakeMagnitude = 0.15f;

    private bool _isGrounded;
    private bool _isClimb;
    private bool _isSprintable;
    private bool _isSprintReset;
    internal bool _isInputEnabled;
    private bool _isFalling;
    private bool _isAttackable;
    internal bool isMovementFrozen = false;

    private float _climbJumpDelay = 0.2f;
    private float _attackEffectLifeTime = 0.05f;

    private Animator _animator;
    internal Rigidbody2D _rigidbody;
    private Transform _transform;
    private SpriteRenderer _spriteRenderer;
    private BoxCollider2D _boxCollider;

    [Header("New Input System Actions")]
    public InputAction moveAction;
    public InputAction jumpAction;
    public InputAction sprintAction;
    public InputAction attackAction;
    public InputAction interactAction;

    private void SetupInput()
    {
        moveAction = new InputAction("Move", binding: "<Gamepad>/leftStick");
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow");

        jumpAction = new InputAction("Jump", binding: "<Keyboard>/space");
        jumpAction.AddBinding("<Gamepad>/buttonSouth");

        sprintAction = new InputAction("Sprint", binding: "<Keyboard>/k");
        sprintAction.AddBinding("<Gamepad>/buttonEast");

        attackAction = new InputAction("Attack", binding: "<Keyboard>/j");
        attackAction.AddBinding("<Gamepad>/buttonWest");

        interactAction = new InputAction("Interact", binding: "<Keyboard>/u");
        interactAction.AddBinding("<Gamepad>/buttonNorth");
    }

    private void Awake() { SetupInput(); }

    private void OnEnable()
    {
        moveAction.Enable(); jumpAction.Enable(); sprintAction.Enable();
        attackAction.Enable(); interactAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable(); jumpAction.Disable(); sprintAction.Disable();
        attackAction.Disable(); interactAction.Disable();
    }

    private void Start()
    {
        _isInputEnabled = true; _isSprintReset = true; _isAttackable = true;
        _animator = gameObject.GetComponent<Animator>();
        _rigidbody = gameObject.GetComponent<Rigidbody2D>();
        _transform = gameObject.GetComponent<Transform>();
        _spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        _boxCollider = gameObject.GetComponent<BoxCollider2D>();

        UpdateLightMeter();
    }

    private void Update()
    {
        updatePlayerState();
        if (_isInputEnabled)
        {
            move(); jumpControl(); fallControl(); sprintControl(); attackControl(); InteractionControl();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.tag == "Wall" && !_isGrounded)
        {
            _rigidbody.gravityScale = 0;
            Vector2 newVelocity; newVelocity.x = 0; newVelocity.y = -2;
            _rigidbody.linearVelocity = newVelocity;
            _isClimb = true; _animator.SetBool("IsClimb", true); _isSprintable = true;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.collider.tag == "Wall" && _isFalling && !_isClimb) OnCollisionEnter2D(collision);
    }

    public void hurt(int damage)
    {
        // ── NEW: snapshot health & charge BEFORE damage is applied ──
        if (RespawnManager.Instance != null)
            RespawnManager.Instance.SavePreDeathState(health, lightCharge);

        gameObject.layer = LayerMask.NameToLayer("PlayerInvulnerable");
        health = Math.Max(health - damage, 0);
        if (health == 0) { die(); return; }

        _animator.SetTrigger("IsHurt");
        Vector2 newVelocity; newVelocity.x = 0; newVelocity.y = 0;
        _rigidbody.linearVelocity = newVelocity;
        _spriteRenderer.color = invulnerableColor;

        Vector2 newForce;
        newForce.x = -_transform.localScale.x * hurtRecoil.x; newForce.y = hurtRecoil.y;
        _rigidbody.AddForce(newForce, ForceMode2D.Impulse);

        _isInputEnabled = false;
        StartCoroutine(recoverFromHurtCoroutine());
    }

    private IEnumerator recoverFromHurtCoroutine()
    {
        yield return new WaitForSeconds(hurtTime); _isInputEnabled = true;
        yield return new WaitForSeconds(hurtRecoverTime);
        _spriteRenderer.color = Color.white; gameObject.layer = LayerMask.NameToLayer("Player");
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.tag == "Wall") { _isClimb = false; _animator.SetBool("IsClimb", false); _rigidbody.gravityScale = 1; }
    }

    private void updatePlayerState()
    {
        _isGrounded = checkGrounded();
        _animator.SetBool("IsGround", _isGrounded);
        float verticalVelocity = _rigidbody.linearVelocity.y;
        _animator.SetBool("IsDown", verticalVelocity < 0);

        if (_isGrounded && verticalVelocity == 0)
        {
            _animator.SetBool("IsJump", false); _animator.ResetTrigger("IsJumpFirst");
            _animator.ResetTrigger("IsJumpSecond"); _animator.SetBool("IsDown", false);
            jumpLeft = 1; _isClimb = false; _isSprintable = true;
        }
        else if (_isClimb) { jumpLeft = 1; }
    }

    private void move()
    {
        Vector2 moveInput = moveAction.ReadValue<Vector2>();
        float horizontalMovement = moveInput.x * moveSpeed;
        Vector2 newVelocity; newVelocity.x = horizontalMovement; newVelocity.y = _rigidbody.linearVelocity.y;
        _rigidbody.linearVelocity = newVelocity;

        if (!_isClimb)
        {
            float moveDirection = -transform.localScale.x * horizontalMovement;
            if (moveDirection < 0)
            {
                Vector3 newScale; newScale.x = horizontalMovement < 0 ? 1 : -1; newScale.y = 1; newScale.z = 1;
                transform.localScale = newScale;
                if (_isGrounded) _animator.SetTrigger("IsRotate");
            }
            else if (moveDirection > 0) { _animator.SetBool("IsRun", true); }
        }
        if (Mathf.Abs(moveInput.x) < 0.1f) { _animator.SetTrigger("stopTrigger"); _animator.ResetTrigger("IsRotate"); _animator.SetBool("IsRun", false); }
        else { _animator.ResetTrigger("stopTrigger"); }
    }

    private void jumpControl() { if (!jumpAction.WasPressedThisFrame()) return; if (_isClimb) climbJump(); else if (jumpLeft > 0) jump(); }
    private void fallControl() { if (jumpAction.WasReleasedThisFrame() && !_isClimb) { _isFalling = true; fall(); } else { _isFalling = false; } }
    private void sprintControl() { if (sprintAction.WasPressedThisFrame() && _isSprintable && _isSprintReset) sprint(); }
    private void attackControl() { if (attackAction.WasPressedThisFrame() && !_isClimb && _isAttackable) attack(); }

    private void InteractionControl()
    {
        if (DialogueManager.Instance != null && DialogueManager.Instance.isDialogueActive) return;

        if (interactAction.WasPressedThisFrame())
        {
            if (_isLightUsable && lightCharge >= lightCost)
            {
                if (nearbyLamp != null)
                    StartLampDialogue();
                else
                    UseLightPower();
            }
            else
            {
                Meter meter = FindObjectOfType<Meter>();
                if (meter != null) meter.TriggerShake();
            }
        }
    }

    private void die()
    {
        _animator.SetTrigger("IsDead"); _isInputEnabled = false;
        Vector2 newVelocity; newVelocity.x = 0; newVelocity.y = 0; _rigidbody.linearVelocity = newVelocity;
        _spriteRenderer.color = invulnerableColor;
        Vector2 newForce; newForce.x = -_transform.localScale.x * deathRecoil.x; newForce.y = deathRecoil.y;
        _rigidbody.AddForce(newForce, ForceMode2D.Impulse);
        StartCoroutine(deathCoroutine());
    }

    private IEnumerator deathCoroutine()
    {
        var material = _boxCollider.sharedMaterial;
        material.bounciness = 0.3f;
        material.friction = 0.3f;
        _boxCollider.enabled = false;
        _boxCollider.enabled = true;
        yield return new WaitForSeconds(deathDelay);
        material.bounciness = 0;
        material.friction = 0;

        // ── CHANGED: respawn at checkpoint instead of restarting the scene ──
        if (RespawnManager.Instance != null)
            RespawnManager.Instance.RespawnPlayer();
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);   // fallback
    }

    private bool checkGrounded()
    {
        Bounds bounds = _boxCollider.bounds;
        Vector2 origin = new Vector2(bounds.center.x, bounds.min.y + 0.05f);
        float radius = bounds.extents.x * 0.8f;
        LayerMask layerMask = LayerMask.GetMask("Platform");
        return Physics2D.OverlapCircle(origin, radius, layerMask);
    }

    private void jump()
    {
        Vector2 newVelocity; newVelocity.x = _rigidbody.linearVelocity.x; newVelocity.y = jumpSpeed;
        _rigidbody.linearVelocity = newVelocity; _animator.SetBool("IsJump", true); jumpLeft -= 1;
        // Double-jump animation logic
        /*
        if (jumpLeft == 0)
        {
            _animator.SetTrigger("IsJumpSecond");
        }
        else if (jumpLeft == 1)
        {
            if (!_isGrounded) _animator.SetTrigger("IsAirJump");
            _animator.SetTrigger("IsJumpFirst");
        }
        */

        // Single-jump animation
        _animator.SetTrigger("IsJumpFirst");
    }

    private void climbJump()
    {
        Vector2 realClimbJumpForce; realClimbJumpForce.x = climbJumpForce.x * transform.localScale.x; realClimbJumpForce.y = climbJumpForce.y;
        _rigidbody.AddForce(realClimbJumpForce, ForceMode2D.Impulse);
        _animator.SetTrigger("IsClimbJump"); _animator.SetTrigger("IsJumpFirst");
        _isInputEnabled = false; StartCoroutine(climbJumpCoroutine(_climbJumpDelay));
    }

    private IEnumerator climbJumpCoroutine(float delay)
    {
        yield return new WaitForSeconds(delay); _isInputEnabled = true; _animator.ResetTrigger("IsClimbJump");
        Vector3 newScale; newScale.x = -transform.localScale.x; newScale.y = 1; newScale.z = 1;
        transform.localScale = newScale;
    }

    private void fall() { Vector2 newVelocity; newVelocity.x = _rigidbody.linearVelocity.x; newVelocity.y = -fallSpeed; _rigidbody.linearVelocity = newVelocity; }

    private void sprint()
    {
        _isInputEnabled = false; _isSprintable = false; _isSprintReset = false;
        Vector2 newVelocity; newVelocity.x = transform.localScale.x * (_isClimb ? sprintSpeed : -sprintSpeed); newVelocity.y = 0;
        _rigidbody.linearVelocity = newVelocity;
        if (_isClimb) { Vector3 newScale; newScale.x = -transform.localScale.x; newScale.y = 1; newScale.z = 1; transform.localScale = newScale; }
        _animator.SetTrigger("IsSprint"); StartCoroutine(sprintCoroutine(sprintTime, sprintInterval));
    }

    private IEnumerator sprintCoroutine(float sprintDelay, float sprintInterval) { yield return new WaitForSeconds(sprintDelay); _isInputEnabled = true; _isSprintable = true; yield return new WaitForSeconds(sprintInterval); _isSprintReset = true; }

    private void attack()
    {
        Vector2 moveInput = moveAction.ReadValue<Vector2>(); float verticalDirection = moveInput.y;
        if (verticalDirection > 0.5f) attackUp();
        else if (verticalDirection < -0.5f && !_isGrounded) attackDown();
        else attackForward();
        _animator.ResetTrigger("IsJumpFirst");
    }

    private void attackUp() { _animator.SetTrigger("IsAttackUp"); attackUpEffect.SetActive(true); Vector2 detectDirection; detectDirection.x = 0; detectDirection.y = 1; StartCoroutine(attackCoroutine(attackUpEffect, _attackEffectLifeTime, attackInterval, detectDirection, attackUpRecoil)); }
    private void attackForward() { _animator.SetTrigger("IsAttack"); attackForwardEffect.SetActive(true); Vector2 detectDirection; detectDirection.x = -transform.localScale.x; detectDirection.y = 0; Vector2 recoil; recoil.x = transform.localScale.x > 0 ? -attackForwardRecoil.x : attackForwardRecoil.x; recoil.y = attackForwardRecoil.y; StartCoroutine(attackCoroutine(attackForwardEffect, _attackEffectLifeTime, attackInterval, detectDirection, recoil)); }
    private void attackDown() { _animator.SetTrigger("IsAttackDown"); attackDownEffect.SetActive(true); Vector2 detectDirection; detectDirection.x = 0; detectDirection.y = -1; StartCoroutine(attackCoroutine(attackDownEffect, _attackEffectLifeTime, attackInterval, detectDirection, attackDownRecoil)); }

    private IEnumerator attackCoroutine(GameObject attackEffect, float effectDelay, float attackInterval, Vector2 detectDirection, Vector2 attackRecoil)
    {
        Vector2 origin = _transform.position; float radius = 0.6f; float distance = 1.5f;
        LayerMask layerMask = LayerMask.GetMask("Enemy") | LayerMask.GetMask("Trap") | LayerMask.GetMask("Switch") | LayerMask.GetMask("Projectile") | LayerMask.GetMask("Tree") | LayerMask.GetMask("Wall");
        RaycastHit2D[] hitRecList = Physics2D.CircleCastAll(origin, radius, detectDirection, distance, layerMask);

        bool hitEnemy = false;

        foreach (RaycastHit2D hitRec in hitRecList)
        {
            GameObject obj = hitRec.collider.gameObject; string layerName = LayerMask.LayerToName(obj.layer);

            // Spawn effect on the edge of the struck object
            if (hitEffectPrefab != null &&
               (layerName == "Enemy" || layerName == "Wall" /*|| layerName == "Tree" || layerName == "Switch" || layerName == "Trap" || layerName == "Projectile"*/))
            {
                // The exact point on the collider's edge where the cast hit
                Vector2 hitPoint = hitRec.point;

                // Direction from player to the hit point (makes the slash point "into" the enemy)
                Vector2 dirToHit = (hitPoint - origin).normalized;

                // Calculate rotation. (Assumes the effect sprite points RIGHT at 0 degrees)
                float angle = Mathf.Atan2(dirToHit.y, dirToHit.x) * Mathf.Rad2Deg;
                Quaternion hitRotation = Quaternion.Euler(0, 0, angle);

                Instantiate(hitEffectPrefab, hitPoint, hitRotation);
            }
            // --------------------------------

            if (layerName == "Switch") { Switch swithComponent = obj.GetComponent<Switch>(); if (swithComponent != null) swithComponent.turnOn(); }
            else if (layerName == "Enemy") { EnemyController enemyController = obj.GetComponent<EnemyController>(); if (enemyController != null) { enemyController.hurt(1); AddLightCharge(); hitEnemy = true; } else { Move enemy = (Move)obj.GetComponentInParent<Move>(); enemy.hurt(1); AddLightCharge(); hitEnemy = true; }; }
            else if (layerName == "Projectile") { Destroy(obj); }
            else if (layerName == "Tree") { RedTree tree = obj.GetComponent<RedTree>(); if (tree != null) tree.onHit(); }
        }

        if (hitRecList.Length > 0)
        {
            _rigidbody.linearVelocity = attackRecoil;

            if (hitEnemy)
            {
                // HOLLOW KNIGHT COMBAT FEEL:
                // 1. Reset air actions (allows pogo bouncing and air dashes after hitting enemies)
                jumpLeft = Mathf.Max(jumpLeft, 1);
                _isSprintable = true;
                _isSprintReset = true;

                // 2. Hitstop (Freeze frame for impact)
                yield return StartCoroutine(HitStop(hitStopDuration));

                // 3. Screen shake (Starts right as freeze ends)
                if (CameraShake.Instance != null)
                {
                    CameraShake.Instance.Shake(shakeDuration, shakeMagnitude);
                }
            }
        }

        yield return new WaitForSeconds(effectDelay); attackEffect.SetActive(false);
        _isAttackable = false; yield return new WaitForSeconds(attackInterval); _isAttackable = true;
    }

    /// <summary>
    /// Pauses the game briefly to give attacks weight. 
    /// Preserves previous timeScale so it doesn't interfere with pause menus.
    /// </summary>
    private IEnumerator HitStop(float duration)
    {
        float previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(duration);
        Time.timeScale = previousTimeScale;
    }

    public void heal(int amount) { if (health <= 0) return; health = Math.Min(health + amount, maxHealth); }
    public void healFullAnimated() { if (health <= 0 || health >= maxHealth) return; StartCoroutine(healFullCoroutine()); }
    private IEnumerator healFullCoroutine() { int targetHealth = maxHealth; while (health < targetHealth) { health++; yield return new WaitForSeconds(0.2f); } }

    /// <summary>
    /// Called by RespawnManager after the death animation.
    /// Resets every piece of player state so the character is
    /// ready to play again at the checkpoint.
    /// </summary>
    public void Respawn(Vector3 position, int savedHealth, float savedCharge)
    {
        // 1. Stop every running coroutine (hurt-recover, attack cooldowns, hitstop, etc.)
        StopAllCoroutines();

        // 2. Safety: reset time scale in case death happened during hitstop
        Time.timeScale = 1f;

        // 3. Restore position
        _transform.position = position;

        // 4. Restore health & charge
        health = savedHealth;
        lightCharge = savedCharge;
        UpdateLightMeter();

        // 5. Reset physics
        _rigidbody.linearVelocity = Vector2.zero;
        _rigidbody.gravityScale = 1;

        // 6. Reset visuals
        _spriteRenderer.color = Color.white;

        // 7. Reset collision layer
        gameObject.layer = LayerMask.NameToLayer("Player");

        // 8. Reset all gameplay flags
        _isInputEnabled = true;
        _isClimb = false;
        _isSprintable = true;
        _isSprintReset = true;
        _isAttackable = true;
        _isFalling = false;
        isMovementFrozen = false;
        _isLightUsable = true;
        jumpLeft = 1;

        // 9. Deactivate attack VFX (they might still be on)
        attackUpEffect.SetActive(false);
        attackForwardEffect.SetActive(false);
        attackDownEffect.SetActive(false);

        // 10. Reset the physics material the death coroutine modified
        var material = _boxCollider.sharedMaterial;
        material.bounciness = 0;
        material.friction = 0;
        _boxCollider.enabled = false;
        _boxCollider.enabled = true;          // re-enable to apply material

        // 11. Reset the animator back to its default state
        _animator.Rebind();
        _animator.Update(0f);
    }

    /* ############### LIGHT & DIALOGUE METHODS ############### */

    public void AddLightCharge()
    {
        if (lightCharge < maxLightCharge)
        {
            lightCharge = Mathf.Min(lightCharge + chargePerEnemy, maxLightCharge);
            UpdateLightMeter();
        }
    }

    private void UseLightPower()
    {
        lightCharge -= lightCost;
        if (lightCharge < 0) lightCharge = 0;
        _isLightUsable = false;

        WorldLightController worldLight = FindObjectOfType<WorldLightController>();
        if (worldLight != null) worldLight.ResetLight();

        UpdateLightMeter();
        StartCoroutine(LightCooldownCoroutine());
    }

    private void StartLampDialogue()
    {
        lightCharge -= lightCost;
        if (lightCharge < 0) lightCharge = 0;
        _isLightUsable = false;

        WorldLightController worldLight = FindObjectOfType<WorldLightController>();
        if (worldLight != null) worldLight.ResetLight();

        UpdateLightMeter();

        if (nearbyLamp != null)
        {
            if (DialogueManager.Instance != null) DialogueManager.Instance.StartDialogue(nearbyLamp.dialogueLines);
            nearbyLamp.HideInteractText();
        }
        StartCoroutine(LightCooldownCoroutine());
    }

    private void UpdateLightMeter()
    {
        Meter meter = FindObjectOfType<Meter>();
        if (meter != null)
        {
            meter.Value = lightCharge;
        }
    }

    private IEnumerator LightCooldownCoroutine() { yield return new WaitForSeconds(lightCooldown); _isLightUsable = true; }
}