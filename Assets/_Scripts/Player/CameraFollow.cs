using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Camera Dynamics")]
    [Tooltip("How smooth the camera catches up to the player.")]
    public float smoothTime = 0.15f;
    [Tooltip("The area in the center of the screen where the camera doesn't move.")]
    public Vector2 deadZone = new Vector2(2f, 1.5f);
    [Tooltip("How far ahead the camera looks in the direction the player is moving.")]
    public float lookAheadDistance = 2f;
    [Tooltip("How fast the look-ahead shifts.")]
    public float lookAheadSpeed = 2f;

    private Vector3 _velocity = Vector3.zero;
    private float _currentLookAheadX = 0f;
    private float _targetLookAheadX = 0f;
    private Vector3 _lastTargetPosition;

    void Start()
    {
        if (target == null && GlobalController.Instance != null)
            target = GlobalController.Instance.player.transform;

        _lastTargetPosition = target.position;

        // Snap to target immediately on start
        Vector3 startPos = target.position;
        startPos.z = transform.position.z;
        transform.position = startPos;
    }

    void FixedUpdate()
    {
        if (target == null) return;

        Vector3 targetPos = target.position;
        Vector3 currentPos = transform.position;

        // Calculate movement delta to determine look-ahead
        float moveDeltaX = target.position.x - _lastTargetPosition.x;
        if (Mathf.Abs(moveDeltaX) > 0.01f)
            _targetLookAheadX = Mathf.Sign(moveDeltaX) * lookAheadDistance;

        // Smoothly transition the look-ahead
        _currentLookAheadX = Mathf.Lerp(_currentLookAheadX, _targetLookAheadX, Time.deltaTime * lookAheadSpeed);

        float desiredX = target.position.x + _currentLookAheadX;
        float desiredY = target.position.y;

        // Apply Deadzone check
        Vector3 newTargetPos = currentPos;

        float deltaX = desiredX - currentPos.x;
        if (Mathf.Abs(deltaX) > deadZone.x)
        {
            newTargetPos.x = desiredX - Mathf.Sign(deltaX) * deadZone.x;
        }

        float deltaY = desiredY - currentPos.y;
        if (Mathf.Abs(deltaY) > deadZone.y)
        {
            newTargetPos.y = desiredY - Mathf.Sign(deltaY) * deadZone.y;
        }

        newTargetPos.z = transform.position.z;

        // Smooth damp the camera position
        transform.position = Vector3.SmoothDamp(transform.position, newTargetPos, ref _velocity, smoothTime);

        _lastTargetPosition = target.position;
    }
}