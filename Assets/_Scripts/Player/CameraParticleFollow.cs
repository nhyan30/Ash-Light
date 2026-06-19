using UnityEngine;

public class CameraParticleFollow : MonoBehaviour
{
    private Transform _cameraTransform;
    private float _originalZ;

    void Start()
    {
        _cameraTransform = Camera.main.transform;
        _originalZ = transform.position.z;
    }

    void LateUpdate()
    {
        // Follow the camera's X and Y, but stay at the original Z depth
        Vector3 targetPos = _cameraTransform.position;
        transform.position = new Vector3(targetPos.x, targetPos.y, _originalZ);
    }
}