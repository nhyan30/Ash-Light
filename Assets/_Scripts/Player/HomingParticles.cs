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

    [Header("Audio")]
    public AudioClip soulCollectedSFX;

    private ParticleSystem _ps;
    private ParticleSystem.Particle[] _particles;
    private float[] _particleSpeeds;
    private int _numParticlesAlive;

    void Start()
    {
        _ps = GetComponent<ParticleSystem>();

        _particles = new ParticleSystem.Particle[_ps.main.maxParticles];
        _particleSpeeds = new float[_ps.main.maxParticles];

        for (int i = 0; i < _particleSpeeds.Length; i++)
            _particleSpeeds[i] = startSpeed;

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
                _particles[i].remainingLifetime = -1f;
            }
            else
            {
                _particleSpeeds[i] = Mathf.Min(_particleSpeeds[i] + acceleration * Time.deltaTime, maxSpeed);

                Vector3 directionToTarget = (target.position - _particles[i].position).normalized;
                Vector3 desiredVelocity = directionToTarget * _particleSpeeds[i];

                _particles[i].velocity = Vector3.Lerp(_particles[i].velocity, desiredVelocity, Time.deltaTime * steerStrength);
            }
        }

        _ps.SetParticles(_particles, _numParticlesAlive);

        if (_ps.particleCount == 0)
        {
            // Play the sound of the soul being absorbed before destroying
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(soulCollectedSFX);
            Destroy(gameObject);
        }
    }
}