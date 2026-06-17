using System.Collections;
using UnityEngine;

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
    private bool _isPlayerOn = false;
    private bool _isReturning = false;
    private bool _isAtTarget = false;

    private Rigidbody2D _rigidbody;
    private Coroutine _returnCoroutine;

    void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _startPosition = transform.position;
        _targetPosition = _startPosition + new Vector3(0, travelDistance, 0);
    }

    private void Update()
    {
        // Move towards target if player is on and not currently returning
        if (_isPlayerOn && !_isReturning)
        {
            if (Vector2.Distance(transform.position, _targetPosition) > 0.05f)
            {
                Vector2 newPos = Vector2.MoveTowards(transform.position, _targetPosition, moveSpeed * Time.deltaTime);
                _rigidbody.MovePosition(newPos);
                _isAtTarget = false;
            }
            else if (!_isAtTarget)
            {
                // Snap exactly to target to prevent micro-drift
                _rigidbody.MovePosition(_targetPosition);
                _isAtTarget = true;
            }
        }
        else if (_isReturning)
        {
            // Return to start
            if (Vector2.Distance(transform.position, _startPosition) > 0.05f)
            {
                Vector2 newPos = Vector2.MoveTowards(transform.position, _startPosition, returnSpeed * Time.deltaTime);
                _rigidbody.MovePosition(newPos);
            }
            else
            {
                // Reached start, stop returning
                _rigidbody.MovePosition(_startPosition);
                _isReturning = false;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.gameObject == GlobalController.Instance.player)
        {
            // Only trigger if the player is landing on top of the platform
            if (collision.transform.position.y > transform.position.y)
            {
                _isPlayerOn = true;
                _isReturning = false; // Cancel any return trip

                // Stop the delayed return if the player lands back on it
                if (_returnCoroutine != null)
                {
                    StopCoroutine(_returnCoroutine);
                    _returnCoroutine = null;
                }
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.gameObject == GlobalController.Instance.player)
        {
            _isPlayerOn = false;

            // Start the delayed return trip instead of instantly returning
            if (_returnCoroutine != null)
            {
                StopCoroutine(_returnCoroutine);
            }
            _returnCoroutine = StartCoroutine(ReturnAfterDelay());
        }
    }

    private IEnumerator ReturnAfterDelay()
    {
        // Wait briefly to see if the player is just walking around and triggering micro-exits
        yield return new WaitForSeconds(returnDelay);

        // If the player hasn't landed back on the platform, start returning
        if (!_isPlayerOn)
        {
            _isReturning = true;
        }
    }
}