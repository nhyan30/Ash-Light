using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Focus Offset")]
    public float focusOffsetY = 1.5f;

    [Header("Follow")]
    public float smoothTimeX = 0.12f;
    public float smoothTimeY = 0.18f;
    public Vector2 deadZone = new Vector2(2f, 1.5f);

    [Header("Horizontal Look Ahead")]
    public float lookAheadDistance = 2f;
    public float lookAheadLerpSpeed = 8f;
    public float horizontalMoveThreshold = 0.05f;

    [Header("Vertical Look")]
    public float verticalLookDistance = 3f;
    public float verticalLookLerpSpeed = 8f;

    [Tooltip("How long the player must hold up/down before the camera starts looking.")]
    public float verticalLookHoldDelay = 0.12f;

    private Vector3 _lastTargetPosition;

    private float _currentLookAheadX;
    private float _targetLookAheadX;

    private float _currentVerticalLook;
    private float _targetVerticalLook;
    private float _verticalLookHoldTimer;

    private float _velocityX;
    private float _velocityY;

    private Vector3 _shakeOffset;
    private Vector3 _followPosition;

    private void Start()
    {
        if (target == null && GlobalController.Instance != null)
            target = GlobalController.Instance.player.transform;

        if (target == null)
            return;

        _lastTargetPosition = target.position;
        _followPosition = transform.position;

        Vector3 startPos = target.position;
        startPos.z = transform.position.z;
        transform.position = startPos;
    }

    private void LateUpdate()
    {
        if (float.IsNaN(target.position.sqrMagnitude))
            return;

        if (target == null) return;

        // Shake should never affect camera logic, only final rendering position.
        _shakeOffset = CameraShake.Instance != null
            ? CameraShake.Instance.GetShakeOffset()
            : Vector3.zero;

        // Camera position WITHOUT shake
        Vector3 camPos = _followPosition;

        Vector3 targetPos = target.position;

        // --------------------------------------------------
        // 1) Horizontal look-ahead target
        // --------------------------------------------------
        float deltaX = targetPos.x - _lastTargetPosition.x;

        if (Mathf.Abs(deltaX) > horizontalMoveThreshold)
            _targetLookAheadX = Mathf.Sign(deltaX) * lookAheadDistance;

        _currentLookAheadX = Mathf.Lerp(
            _currentLookAheadX,
            _targetLookAheadX,
            lookAheadLerpSpeed * Time.deltaTime
        );

        // --------------------------------------------------
        // 2) Vertical look target smoothing
        // --------------------------------------------------
        _currentVerticalLook = Mathf.Lerp(
            _currentVerticalLook,
            _targetVerticalLook,
            verticalLookLerpSpeed * Time.deltaTime
        );

        // --------------------------------------------------
        // 3) Build desired focus point
        //    This is the important part:
        //    vertical look is part of the desired target,
        //    NOT added afterward.
        // --------------------------------------------------
        float desiredFocusX = targetPos.x + _currentLookAheadX;
        float desiredFocusY = targetPos.y + focusOffsetY + _currentVerticalLook;

        // --------------------------------------------------
        // 4) Dead-zone solve
        //    Move the camera only if the desired focus exits
        //    the dead zone relative to the current camera pos.
        // --------------------------------------------------
        float targetCamX = camPos.x;
        float targetCamY = camPos.y;

        float diffX = desiredFocusX - camPos.x;
        if (diffX > deadZone.x)
            targetCamX = desiredFocusX - deadZone.x;
        else if (diffX < -deadZone.x)
            targetCamX = desiredFocusX + deadZone.x;

        float diffY = desiredFocusY - camPos.y;
        if (diffY > deadZone.y)
            targetCamY = desiredFocusY - deadZone.y;
        else if (diffY < -deadZone.y)
            targetCamY = desiredFocusY + deadZone.y;

        // --------------------------------------------------
        // 5) Smooth toward the resolved camera target
        // --------------------------------------------------
        float newX = Mathf.SmoothDamp(camPos.x, targetCamX, ref _velocityX, smoothTimeX);
        float newY = Mathf.SmoothDamp(camPos.y, targetCamY, ref _velocityY, smoothTimeY);

        Vector3 finalPos = new Vector3(newX, newY, transform.position.z);
        finalPos += _shakeOffset;

        //transform.position = finalPos;
        _followPosition = new Vector3(
    newX,
    newY,
    transform.position.z
);

        transform.position = _followPosition + _shakeOffset;

        _lastTargetPosition = targetPos;
    }

    /// <summary>
    /// yInput should be:
    ///  1 = look up
    /// -1 = look down
    ///  0 = neutral
    /// </summary>
    public void SetVerticalLook(float yInput)
    {
        // Optional hold delay so tapping up/down doesn't instantly move the camera.
        if (Mathf.Abs(yInput) > 0.5f)
        {
            _verticalLookHoldTimer += Time.deltaTime;

            if (_verticalLookHoldTimer >= verticalLookHoldDelay)
                _targetVerticalLook = Mathf.Sign(yInput) * verticalLookDistance;
        }
        else
        {
            _verticalLookHoldTimer = 0f;
            _targetVerticalLook = 0f;
        }
    }

    /// <summary>
    /// If you ever want to force-reset the camera look state (e.g. on respawn / cutscene).
    /// </summary>
    public void ResetLookOffsets()
    {
        _targetLookAheadX = 0f;
        _currentLookAheadX = 0f;

        _targetVerticalLook = 0f;
        _currentVerticalLook = 0f;

        _verticalLookHoldTimer = 0f;
    }
}