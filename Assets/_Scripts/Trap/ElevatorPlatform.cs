using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ElevatorPlatform : MonoBehaviour
{
    [Header("Elevator Settings")]
    [Tooltip("How far the elevator moves. Positive = Up, Negative = Down.")]
    public float travelDistance = 5f;

    public float moveSpeed = 2f;
    public float returnSpeed = 1.5f;

    [Tooltip("How long to wait after the player steps off before returning.")]
    public float returnDelay = 0.2f;

    private Vector3 _startPosition;
    private Vector3 _targetPosition;

    private bool _isPlayerOn;
    private bool _isReturning;
    private bool _isAtTarget;

    private Rigidbody2D _rigidbody;
    private Rigidbody2D _playerRb;
    private PlayerController _playerController;
    private Coroutine _returnCoroutine;

    private Transform _currentPlayer;

    private void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();

        _startPosition = transform.position;
        _targetPosition = _startPosition + new Vector3(0f, travelDistance, 0f);

        _rigidbody.bodyType = RigidbodyType2D.Kinematic;
        _rigidbody.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    private void FixedUpdate()
    {
        if (_isPlayerOn && !_isReturning)
        {
            MoveTowardsTarget();
        }
        else if (_isReturning)
        {
            ReturnToStart();
        }
    }

    private void MoveTowardsTarget()
    {
        if (Vector2.Distance(transform.position, _targetPosition) > 0.01f)
        {
            Vector2 newPos = Vector2.MoveTowards(
                _rigidbody.position,
                _targetPosition,
                moveSpeed * Time.fixedDeltaTime);

            Vector2 delta = newPos - _rigidbody.position;
            _rigidbody.MovePosition(newPos);

            if (_playerRb != null)
            {
                Vector2 playerVel = _playerRb.linearVelocity;
                playerVel.y = delta.y / Time.fixedDeltaTime;
                _playerRb.linearVelocity = playerVel;
            }

            _isAtTarget = false;
        }
        else if (!_isAtTarget)
        {
            _rigidbody.MovePosition(_targetPosition);
            _isAtTarget = true;
        }
    }

    private void ReturnToStart()
    {
        if (Vector2.Distance(transform.position, _startPosition) > 0.01f)
        {
            Vector2 newPos = Vector2.MoveTowards(
                _rigidbody.position,
                _startPosition,
                returnSpeed * Time.fixedDeltaTime);

            Vector2 delta = newPos - _rigidbody.position;
            _rigidbody.MovePosition(newPos);

            if (_playerRb != null)
            {
                Vector2 playerVel = _playerRb.linearVelocity;
                playerVel.y = delta.y / Time.fixedDeltaTime;
                _playerRb.linearVelocity = playerVel;
            }
        }
        else
        {
            _rigidbody.MovePosition(_startPosition);
            _isReturning = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.gameObject != GlobalController.Instance.player)
            return;

        ContactPoint2D contact = collision.GetContact(0);

        // Ensure player landed on top
        if (contact.normal.y < 0.1f)
        {
            _isPlayerOn = true;
            _isReturning = false;

            _currentPlayer = collision.transform;
            _playerRb = collision.collider.GetComponent<Rigidbody2D>();
            _playerController = collision.collider.GetComponent<PlayerController>();

            // Make player move with elevator
            _currentPlayer.SetParent(transform);

            if (_playerController != null)
                _playerController.isOnMovingPlatform = true;

            if (_returnCoroutine != null)
            {
                StopCoroutine(_returnCoroutine);
                _returnCoroutine = null;
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.gameObject != GlobalController.Instance.player)
            return;

        if (_playerController != null)
            _playerController.isOnMovingPlatform = false;

        if (_currentPlayer != null)
        {
            _currentPlayer.SetParent(null);
            _currentPlayer = null;
        }

        _playerRb = null;
        _playerController = null;
        _isPlayerOn = false;

        if (_returnCoroutine != null)
        {
            StopCoroutine(_returnCoroutine);
        }

        _returnCoroutine = StartCoroutine(ReturnAfterDelay());
    }

    private IEnumerator ReturnAfterDelay()
    {
        yield return new WaitForSeconds(returnDelay);

        if (!_isPlayerOn)
        {
            _isReturning = true;
        }
    }
}