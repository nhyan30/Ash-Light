using UnityEngine;

public class BossWall : MonoBehaviour
{
    [Header("Optional Effects")]
    public float shakeDuration = 0.5f;
    public float shakeMagnitude = 0.4f;

    public void DestroyWall()
    {
        if (CameraShake.Instance != null)
            CameraShake.Instance.Shake(shakeDuration, shakeMagnitude);

        Destroy(gameObject);
    }
}