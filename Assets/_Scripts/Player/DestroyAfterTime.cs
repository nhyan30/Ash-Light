using UnityEngine;

public class DestroyAfterTime : MonoBehaviour
{
    public float lifetime = 0.25f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }
}