using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class HomingParticles : MonoBehaviour
{
    public Transform target;
    public float speed = 12f;
    public float steerStrength = 5f;

    private ParticleSystem _ps;
    private ParticleSystem.Particle[] _particles;
    private int _numParticlesAlive;

    void Start()
    {
        _ps = GetComponent<ParticleSystem>();
        _particles = new ParticleSystem.Particle[_ps.main.maxParticles];

        // Auto-destroy after the system finishes playing
        Destroy(gameObject, _ps.main.duration + 1f);
    }

    void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        _numParticlesAlive = _ps.GetParticles(_particles);

        for (int i = 0; i < _numParticlesAlive; i++)
        {
            Vector3 directionToTarget = (target.position - _particles[i].position).normalized;
            Vector3 desiredVelocity = directionToTarget * speed;

            // Smoothly steer the particle towards the target
            _particles[i].velocity = Vector3.Lerp(_particles[i].velocity, desiredVelocity, Time.deltaTime * steerStrength);
        }

        _ps.SetParticles(_particles, _numParticlesAlive);
    }
}