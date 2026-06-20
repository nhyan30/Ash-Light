using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class HomingParticles : MonoBehaviour
{
    public Transform target;
    public float startSpeed = 2f;
    public float maxSpeed = 15f;
    public float acceleration = 10f;
    public float steerStrength = 8f;
    public float catchDistance = 0.4f;

    private ParticleSystem _ps;
    private ParticleSystem.Particle[] _particles;
    private float[] _particleSpeeds;
    private int _numParticlesAlive;

    void Start()
    {
        _ps = GetComponent<ParticleSystem>();

        //// Override lifetime so they never die until they hit the target
        //var main = _ps.main;
        //main.startLifetime = Mathf.Infinity;

        _particles = new ParticleSystem.Particle[_ps.main.maxParticles];
        _particleSpeeds = new float[_ps.main.maxParticles];


        // Initialize all particle speeds to start speed
        for (int i = 0; i < _particleSpeeds.Length; i++)
            _particleSpeeds[i] = startSpeed;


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
            float dist = Vector3.Distance(_particles[i].position, target.position);

            if (dist < catchDistance)
            {
                // Particle reached the axe, kill it
                _particles[i].remainingLifetime = -1f;
            }
            else
            {
                // Accelerate the particle over time (progressive speed)
                _particleSpeeds[i] = Mathf.Min(_particleSpeeds[i] + acceleration * Time.deltaTime, maxSpeed);

                Vector3 directionToTarget = (target.position - _particles[i].position).normalized;
                Vector3 desiredVelocity = directionToTarget * _particleSpeeds[i];

                // Smoothly steer the particle towards the target
                _particles[i].velocity = Vector3.Lerp(_particles[i].velocity, desiredVelocity, Time.deltaTime * steerStrength);
            }
        }

        _ps.SetParticles(_particles, _numParticlesAlive);

        // If all particles have been caught/removed, destroy the system
        if (_ps.particleCount == 0)
        {
            Destroy(gameObject);
        }
    }
}