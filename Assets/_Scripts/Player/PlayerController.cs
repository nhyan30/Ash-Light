using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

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

    [Header("Colors")]
    public Color hurtColor = new Color(1f, 0f, 0f, 0.78f); // Red with alpha 178 (~0.7)
    public Color deathColor = new Color(1f, 1f, 1f, 0.78f); // White with alpha 178 (~0.7)

    public Vector2 hurtRecoil;
    public float hurtTime;
    public float hurtRecoverTime;
    public Vector2 deathRecoil;
    public float deathDelay;

    public Vector2 attackUpRecoil;
    public Vector2 attackForwardRecoil;
    public Vector2 attackDownRecoil;

    [Header("Combat VFX")]
    public Transform axeTransform;
    public GameObject attackUpEffect;
    public GameObject attackForwardEffect;
    public GameObject attackDownEffect;

    [Header("Hit Effect")]
    public GameObject hitEffectPrefab;

    [Header("Light Power")]
    [Range(0f, 1f)]
    public float lightCharge = 0f;
    public float maxLightCharge = 1f;
    public float lightCost = 0.25f;
    public float chargePerEnemy = 0.25f;
    public float lightCooldown = 1.0f;
    [Tooltip("How many seconds it takes for the lightCost to deplete while lit.")]
    public float lightActiveDuration = 1f; // Reduced from 4f to 1f so it drains during the flash
    private bool _isLightUsable = true;
    private bool _isLightActive = false;
    private float _lightDrainAmount = 0f;

    [Header("Interaction")]
    public Shrine nearbyShrine = null;
    public GameObject shrineTransferVFX;


    [Header("Collectibles")]
    public int foodCount = 0;
    public int redPowderCount = 0;

    [Header("Combat Feel")]
    public float hitStopDuration = 0.06f;
    public float shakeDuration = 0.1f;
    public float shakeMagnitude = 0.15f;

    [Header("Audio SFX")]
    public AudioClip jumpSFX;
    public AudioClip landSFX;
    public AudioClip footstepSFX;
    public AudioClip attackSFX;
    public AudioClip collectSFX;
    public AudioClip hurtSFX; // Damage taken
    public AudioClip hitEnemySFX; // Dealing damage
    public AudioClip lightPowerSFX; // Using light

    private bool _isGrounded;
    private bool _wasGrounded; // For landing detection
    private bool _isClimb;
    private bool _isSprintable;
    private bool _isSprintReset;
    internal bool _isInputEnabled;
    private bool _isFalling;
    private bool _isAttackable;
    internal bool isMovementFrozen = false;
    internal bool isOnMovingPlatform = false;

    private float _climbJumpDelay = 0.2f;
    private float _attackEffectLifeTime = 0.05f;

    private Animator _animator;
    internal Rigidbody2D _rigidbody;
    private Transform _transform;
    private SpriteRenderer _spriteRenderer;
    private BoxCollider2D _boxCollider;

    private CameraFollow _cameraFollow; // Reference to camera for looking up/down

    [Header("New Input System Actions")]
    public InputAction moveAction;
    public InputAction jumpAction;
    public InputAction sprintAction;
    public InputAction attackAction;
    public InputAction interactAction;

    // Consumable actions
    private InputAction useFoodAction;
    private InputAction useRedPowderAction;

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
        useFoodAction = new InputAction("UseFood", binding: "<Keyboard>/i");
        useFoodAction.AddBinding("<Gamepad>/rightShoulder"); // R1
        useRedPowderAction = new InputAction("UseRedPowder", binding: "<Keyboard>/o");
        useRedPowderAction.AddBinding("<Gamepad>/leftShoulder"); // L1
    }

    private void Awake() { SetupInput(); }

    private void OnEnable()
    {
        moveAction.Enable(); jumpAction.Enable(); sprintAction.Enable();
        attackAction.Enable(); interactAction.Enable();
        useFoodAction.Enable(); useRedPowderAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable(); jumpAction.Disable(); sprintAction.Disable();
        attackAction.Disable(); interactAction.Disable();
        useFoodAction.Disable(); useRedPowderAction.Disable();
    }

    private void Start()
    {
        _isInputEnabled = true; _isSprintReset = true; _isAttackable = true;
        _animator = GetComponent<Animator>();
        _rigidbody = GetComponent<Rigidbody2D>();
        _transform = GetComponent<Transform>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _boxCollider = GetComponent<BoxCollider2D>();
        _cameraFollow = FindObjectOfType<CameraFollow>();

        UpdateLightBar();
    }

    private void Update()
    {
        updatePlayerState();

        if (_isLightActive)
        {
            float drainRate = lightCost / lightActiveDuration;
            float actualDrain = drainRate * Time.deltaTime;

            lightCharge -= actualDrain;
            _lightDrainAmount -= actualDrain;

            if (_lightDrainAmount <= 0f || lightCharge <= 0f)
            {
                _isLightActive = false;
                _lightDrainAmount = 0f;
            }
            UpdateLightBar();
        }

        if (_isInputEnabled)
        {
            move(); jumpControl(); fallControl(); sprintControl(); attackControl(); InteractionControl(); ItemControl();
        }

        // Handle Camera Vertical Look (Up/Down arrows or W/S)
        if (_cameraFollow != null)
        {
            Vector2 moveInput = moveAction.ReadValue<Vector2>();
            _cameraFollow.SetVerticalLook(moveInput.y);
        }
    }

    /* ── COMMENTED OUT: Climb Logic ──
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
    */

    /* ── COMMENTED OUT: Climb Logic ──
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.collider.tag == "Wall" && _isFalling && !_isClimb) OnCollisionEnter2D(collision);
    }
    */

    public void hurt(int damage)
    {
        if (RespawnManager.Instance != null)
            RespawnManager.Instance.SavePreDeathState(health, lightCharge);

        gameObject.layer = LayerMask.NameToLayer("PlayerInvulnerable");
        health = Math.Max(health - damage, 0);
        if (health == 0) { die(); return; }

        _animator.SetTrigger("IsHurt");
        Vector2 newVelocity; newVelocity.x = 0; newVelocity.y = 0;
        _rigidbody.linearVelocity = newVelocity;

        // ── CHANGED: Red with alpha 178 ──
        _spriteRenderer.color = hurtColor;

        Vector2 newForce;
        newForce.x = -_transform.localScale.x * hurtRecoil.x; newForce.y = hurtRecoil.y;
        _rigidbody.AddForce(newForce, ForceMode2D.Impulse);

        _isInputEnabled = false;
        AudioManager.Instance.PlaySFX(hurtSFX);
        StartCoroutine(recoverFromHurtCoroutine());
    }

    private IEnumerator recoverFromHurtCoroutine()
    {
        yield return new WaitForSeconds(hurtTime); _isInputEnabled = true;
        yield return new WaitForSeconds(hurtRecoverTime);
        _spriteRenderer.color = Color.white; gameObject.layer = LayerMask.NameToLayer("Player");
    }

    /* ── COMMENTED OUT: Climb Logic ──
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.tag == "Wall") { _isClimb = false; _animator.SetBool("IsClimb", false); _rigidbody.gravityScale = 1; }
    }
    */

    private void updatePlayerState()
    {
        _wasGrounded = _isGrounded; // Store previous frame state
        _isGrounded = checkGrounded();
        _animator.SetBool("IsGround", _isGrounded);
        float verticalVelocity = _rigidbody.linearVelocity.y;
        _animator.SetBool("IsDown", verticalVelocity < 0);

        // Play landing sound
        if (!_wasGrounded && _isGrounded)
        {
            AudioManager.Instance.PlaySFX(landSFX);
        }

        // If we are on a moving platform, we are grounded regardless of our Y velocity
        if (_isGrounded && (isOnMovingPlatform || Mathf.Abs(verticalVelocity) < 0.1f))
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

        // Footstep looping audio logic
        bool isMoving = Mathf.Abs(moveInput.x) > 0.1f && _isGrounded;
        AudioManager.Instance.PlayFootsteps(footstepSFX, isMoving);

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

    private void jumpControl() { if (!jumpAction.WasPressedThisFrame()) return; /* if (_isClimb) climbJump(); else */ if (jumpLeft > 0) jump(); }
    private void fallControl() { if (jumpAction.WasReleasedThisFrame() && !_isClimb) { _isFalling = true; fall(); } else { _isFalling = false; } }

    // ── COMMENTED OUT: Sprint Logic ──
    // private void sprintControl() { if (sprintAction.WasPressedThisFrame() && _isSprintable && _isSprintReset) sprint(); }
    private void sprintControl() { }

    private void attackControl() { if (attackAction.WasPressedThisFrame() && !_isClimb && _isAttackable) attack(); }

    private void InteractionControl()
    {
        if (DialogueManager.Instance != null && DialogueManager.Instance.isDialogueActive) return;

        if (interactAction.WasPressedThisFrame())
        {
            WorldLightController worldLight = FindObjectOfType<WorldLightController>();
            bool darknessEnabled = (worldLight != null && worldLight.enableDarknessSystem);

            // Shrine Interaction
            if (nearbyShrine != null && nearbyShrine.CanInteract())
            {
                // Boss Level Shrine (Darkness disabled)
                if (!darknessEnabled)
                {
                    if (lightCharge >= 1.0f)
                    {
                        Shrine targetShrine = nearbyShrine; // Cache it before clearing
                        nearbyShrine = null; // Clear immediately to prevent double triggers
                        targetShrine.StartActivationSequence();
                        StartCoroutine(BossShrineSequence(targetShrine));
                    }
                    else
                    {
                        ProgressBar bar = FindObjectOfType<ProgressBar>();
                        if (bar != null) bar.TriggerShake();
                    }
                }
                // Normal Level Shrine (Darkness enabled)
                else
                {
                    if (_isLightUsable && lightCharge >= lightCost)
                    {
                        StartShrineDialogue();
                    }
                    else
                    {
                        ProgressBar bar = FindObjectOfType<ProgressBar>();
                        if (bar != null) bar.TriggerShake();

                        //Meter meter = FindObjectOfType<Meter>();
                        //if (meter != null) meter.TriggerShake();
                    }
                }
                return;
            }

            // Normal Light Power Usage 
            if (darknessEnabled)
            {
                if (_isLightUsable && lightCharge >= lightCost)
                {
                    UseLightPower();
                }
                else
                {
                    ProgressBar bar = FindObjectOfType<ProgressBar>();
                    if (bar != null) bar.TriggerShake();
                }
            }
            else
            {
                // Darkness disabled, no shrine, just shake the bar if they press U
                ProgressBar bar = FindObjectOfType<ProgressBar>();
                if (bar != null) bar.TriggerShake();
            }
        }
    }
    // --- NEW: Coroutine for Boss Shrine Particle Transfer ---
    private IEnumerator BossShrineSequence(Shrine targetShrine)
    {
        if (targetShrine == null) yield break;

        _isLightUsable = false;
        _isLightActive = true;
        _lightDrainAmount = 1.0f; // Drain the full bar

        HomingParticles homing = null;
        if (shrineTransferVFX != null && axeTransform != null)
        {
            GameObject vfx = Instantiate(shrineTransferVFX, axeTransform.position, Quaternion.identity);
            homing = vfx.GetComponent<HomingParticles>();
            if (homing != null) homing.target = targetShrine.transform;
        }

        // Wait until the light finishes draining
        while (_isLightActive) yield return null;

        // Wait until the homing particles have finished arriving (object gets destroyed when done)
        while (homing != null)
        {
            yield return null;
        }

        // NOW ignite the shrine visually
        targetShrine.IgniteVisuals();

        // Brief pause to admire the fire igniting
        yield return new WaitForSeconds(0.5f);

        // Trigger the dialogue/credits
        targetShrine.Interact();

        StartCoroutine(LightCooldownCoroutine());
    }

    private void ItemControl()
    {
        if (useFoodAction.WasPressedThisFrame())
        {
            bool usedSuccessfully = false;

            if (foodCount > 0 && health < maxHealth)
            {
                foodCount--;
                heal(1);
                usedSuccessfully = true;
            }

            // If it failed (0 food OR full health), shake the UI
            if (!usedSuccessfully)
            {
                HealthDisplay hd = FindObjectOfType<HealthDisplay>();
                if (hd != null) hd.TriggerFoodShake();
            }
        }

        if (useRedPowderAction.WasPressedThisFrame())
        {
            bool usedSuccessfully = false;

            if (redPowderCount > 0 && health < maxHealth)
            {
                redPowderCount--;
                healFullAnimated();
                usedSuccessfully = true;
            }

            // If it failed (0 powder OR full health), shake the UI
            if (!usedSuccessfully)
            {
                HealthDisplay hd = FindObjectOfType<HealthDisplay>();
                if (hd != null) hd.TriggerRedPowderShake();
            }
        }
    }

    private void die()
    {
        _animator.SetTrigger("IsDead"); _isInputEnabled = false;
        Vector2 newVelocity; newVelocity.x = 0; newVelocity.y = 0; _rigidbody.linearVelocity = newVelocity;

        // ── CHANGED: White with alpha 178 ──
        _spriteRenderer.color = deathColor;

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

        if (RespawnManager.Instance != null)
            RespawnManager.Instance.RespawnPlayer();
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private bool checkGrounded()
    {
        Bounds bounds = _boxCollider.bounds;
        Vector2 origin = new Vector2(bounds.center.x, bounds.min.y - 0.02f);
        float radius = bounds.extents.x * 0.8f;
        LayerMask layerMask = LayerMask.GetMask("Platform");
        return Physics2D.OverlapCircle(origin, radius, layerMask);
    }

    private void jump()
    {
        Vector2 newVelocity; newVelocity.x = _rigidbody.linearVelocity.x; newVelocity.y = jumpSpeed;
        _rigidbody.linearVelocity = newVelocity; _animator.SetBool("IsJump", true); jumpLeft -= 1;
        _animator.SetTrigger("IsJumpFirst");
        AudioManager.Instance.PlaySFX(jumpSFX);
        AudioManager.Instance.PlayFootsteps(footstepSFX, false);
    }

    /* ── COMMENTED OUT: Climb Jump Logic ──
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
    */

    private void fall() { Vector2 newVelocity; newVelocity.x = _rigidbody.linearVelocity.x; newVelocity.y = -fallSpeed; _rigidbody.linearVelocity = newVelocity; }

    /* ── COMMENTED OUT: Sprint Logic ──
    private void sprint()
    {
        _isInputEnabled = false; _isSprintable = false; _isSprintReset = false;
        Vector2 newVelocity; newVelocity.x = transform.localScale.x * (_isClimb ? sprintSpeed : -sprintSpeed); newVelocity.y = 0;
        _rigidbody.linearVelocity = newVelocity;
        if (_isClimb) { Vector3 newScale; newScale.x = -transform.localScale.x; newScale.y = 1; newScale.z = 1; transform.localScale = newScale; }
        _animator.SetTrigger("IsSprint"); StartCoroutine(sprintCoroutine(sprintTime, sprintInterval));
    }

    private IEnumerator sprintCoroutine(float sprintDelay, float sprintInterval) { yield return new WaitForSeconds(sprintDelay); _isInputEnabled = true; _isSprintable = true; yield return new WaitForSeconds(sprintInterval); _isSprintReset = true; }
    */

    private void attack()
    {
        Vector2 moveInput = moveAction.ReadValue<Vector2>(); float verticalDirection = moveInput.y;

        /* ── COMMENTED OUT: Attack Up & Down Logic ──
        if (verticalDirection > 0.5f) attackUp();
        else if (verticalDirection < -0.5f && !_isGrounded) attackDown();
        else 
        */
        attackForward();

        _animator.ResetTrigger("IsJumpFirst");
    }

    /* ── COMMENTED OUT: Attack Up & Down Logic ──
    private void attackUp() { _animator.SetTrigger("IsAttackUp"); attackUpEffect.SetActive(true); Vector2 detectDirection; detectDirection.x = 0; detectDirection.y = 1; StartCoroutine(attackCoroutine(attackUpEffect, _attackEffectLifeTime, attackInterval, detectDirection, attackUpRecoil)); }
    private void attackDown() { _animator.SetTrigger("IsAttackDown"); attackDownEffect.SetActive(true); Vector2 detectDirection; detectDirection.x = 0; detectDirection.y = -1; StartCoroutine(attackCoroutine(attackDownEffect, _attackEffectLifeTime, attackInterval, detectDirection, attackDownRecoil)); }
    */

    private void attackForward()
    {
        _animator.SetTrigger("IsAttack");
        attackForwardEffect.SetActive(true);
        AudioManager.Instance.PlaySFX(attackSFX);
        Vector2 detectDirection; detectDirection.x = -transform.localScale.x; detectDirection.y = 0;
        Vector2 recoil; recoil.x = transform.localScale.x > 0 ? -attackForwardRecoil.x : attackForwardRecoil.x; recoil.y = attackForwardRecoil.y;
        StartCoroutine(attackCoroutine(attackForwardEffect, _attackEffectLifeTime, attackInterval, detectDirection, recoil));
    }

    private IEnumerator attackCoroutine(GameObject attackEffect, float effectDelay, float attackInterval, Vector2 detectDirection, Vector2 attackRecoil)
    {
        Vector2 origin = _transform.position; float radius = 0.6f; float distance = 1.5f;
        LayerMask layerMask = LayerMask.GetMask("Enemy") | LayerMask.GetMask("Trap") | LayerMask.GetMask("Switch") | LayerMask.GetMask("Projectile") | LayerMask.GetMask("Tree") | LayerMask.GetMask("Wall");
        RaycastHit2D[] hitRecList = Physics2D.CircleCastAll(origin, radius, detectDirection, distance, layerMask);

        bool hitEnemy = false;

        foreach (RaycastHit2D hitRec in hitRecList)
        {
            GameObject obj = hitRec.collider.gameObject; string layerName = LayerMask.LayerToName(obj.layer);

            if (hitEffectPrefab != null &&
               (layerName == "Enemy" || layerName == "Wall"))
            {
                Vector2 hitPoint = hitRec.point;
                Vector2 dirToHit = hitPoint - origin;

                if (dirToHit.sqrMagnitude < 0.0001f)
                {
                    dirToHit = Vector2.right; // or Vector2.up, or skip effect rotation
                }
                else
                {
                    dirToHit = dirToHit.normalized;
                }
                float angle = Mathf.Atan2(dirToHit.y, dirToHit.x) * Mathf.Rad2Deg;
                Quaternion hitRotation = Quaternion.Euler(0, 0, angle);
                Instantiate(hitEffectPrefab, hitPoint, hitRotation);
            }

            if (layerName == "Switch") { Switch swithComponent = obj.GetComponent<Switch>(); if (swithComponent != null) swithComponent.turnOn(); }
            else if (layerName == "Enemy") { EnemyController enemyController = obj.GetComponent<EnemyController>(); if (enemyController != null) { enemyController.hurt(1); AddLightCharge(); hitEnemy = true; } else { Move enemy = (Move)obj.GetComponentInParent<Move>(); enemy.hurt(1); AddLightCharge(); hitEnemy = true; }; }
            else if (layerName == "Projectile") { Destroy(obj); }
            else if (layerName == "Tree") { BloodTree tree = obj.GetComponent<BloodTree>(); if (tree != null) tree.onHit(); }
        }

        if (hitRecList.Length > 0)
        {
            _rigidbody.linearVelocity = attackRecoil;

            if (hitEnemy)
            {
                jumpLeft = Mathf.Max(jumpLeft, 1);
                _isSprintable = true;
                _isSprintReset = true;

                yield return StartCoroutine(HitStop(hitStopDuration));

                if (CameraShake.Instance != null)
                {
                    CameraShake.Instance.Shake(shakeDuration, shakeMagnitude);
                }
                // Play hit enemy SFX
                AudioManager.Instance.PlaySFX(hitEnemySFX);
            }
        }

        yield return new WaitForSeconds(effectDelay); attackEffect.SetActive(false);
        _isAttackable = false; yield return new WaitForSeconds(attackInterval); _isAttackable = true;
    }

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

    public void Respawn(Vector3 position, int savedHealth, float savedCharge)
    {
        StopAllCoroutines();
        Time.timeScale = 1f;
        _transform.position = position;
        health = savedHealth;
        lightCharge = savedCharge;
        UpdateLightBar();
        _rigidbody.linearVelocity = Vector2.zero;
        _rigidbody.gravityScale = 1;
        _spriteRenderer.color = Color.white;
        gameObject.layer = LayerMask.NameToLayer("Player");
        _isInputEnabled = true;
        _isClimb = false;
        _isSprintable = true;
        _isSprintReset = true;
        _isAttackable = true;
        _isFalling = false;
        isMovementFrozen = false;
        _isLightUsable = true;
        jumpLeft = 1;
        attackUpEffect.SetActive(false);
        attackForwardEffect.SetActive(false);
        attackDownEffect.SetActive(false);
        var material = _boxCollider.sharedMaterial;
        material.bounciness = 0;
        material.friction = 0;
        _boxCollider.enabled = false;
        _boxCollider.enabled = true;
        _animator.Rebind();
        _animator.Update(0f);
    }

    public void CollectFood()
    {
        foodCount++;
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(collectSFX);
        HealthDisplay hd = FindObjectOfType<HealthDisplay>();
        if (hd != null) hd.ShowFoodGain();
    }

    public void CollectRedPowder()
    {
        redPowderCount++;
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(collectSFX);
        HealthDisplay hd = FindObjectOfType<HealthDisplay>();
        if (hd != null) hd.ShowRedPowderGain();
    }

    public void AddLightCharge()
    {
        if (lightCharge < maxLightCharge)
        {
            lightCharge = Mathf.Min(lightCharge + chargePerEnemy, maxLightCharge);
            UpdateLightBar();
        }
    }

    private void UseLightPower()
    {
        _isLightUsable = false;
        _isLightActive = true;
        _lightDrainAmount = lightCost; // Only drain the cost

        WorldLightController worldLight = FindObjectOfType<WorldLightController>();
        if (worldLight != null) worldLight.ResetLight();
        AudioManager.Instance.PlaySFX(lightPowerSFX);

        StartCoroutine(LightCooldownCoroutine());
    }

    private void StartShrineDialogue()
    {
        _isLightUsable = false;
        _isLightActive = true;
        _lightDrainAmount = lightCost; // Only drain the cost

        WorldLightController worldLight = FindObjectOfType<WorldLightController>();
        if (worldLight != null) worldLight.ResetLight();
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(lightPowerSFX);

        if (nearbyShrine != null && DialogueManager.Instance != null)
            DialogueManager.Instance.StartDialogue(nearbyShrine.dialogueLines);

        StartCoroutine(LightCooldownCoroutine());
    }

    private void UpdateLightBar()
    {
        ProgressBar bar = FindObjectOfType<ProgressBar>();
        if (bar != null)
        {
            bar.SetValue(lightCharge);
        }

        //Meter meter = FindObjectOfType<Meter>();
        //if (meter != null)
        //{
        //    meter.Value = lightCharge;
        //}
    }

    private IEnumerator LightCooldownCoroutine()
    {
        // Wait until the light finishes draining
        while (_isLightActive) yield return null;
        // Then apply the standard cooldown
        yield return new WaitForSeconds(lightCooldown);
        _isLightUsable = true;
    }
}