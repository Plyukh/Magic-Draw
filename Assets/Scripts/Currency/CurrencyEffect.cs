using UnityEngine;

public class CurrencyEffect : Move
{
    static readonly ParticleSystem.Particle[] particles = new ParticleSystem.Particle[1000];

    ParticleSystem system;
    Collider2D playerCollider;

    public float seconds;
    public float startSeconds;
    public bool pooled;

    void OnEnable()
    {
        seconds = 0f;
        if (system == null)
        {
            system = GetComponent<ParticleSystem>();
        }

        if (target == null)
        {
            target = GameObject.FindGameObjectWithTag("Player");
        }

        if (target != null && playerCollider == null)
        {
            playerCollider = target.GetComponent<Collider2D>();
        }
    }

    void Update()
    {
        if (system == null || target == null)
        {
            return;
        }

        seconds += Time.deltaTime;
        if (seconds <= startSeconds)
        {
            return;
        }

        int count = system.GetParticles(particles);
        if (count == 0)
        {
            Finish();
            return;
        }

        Vector3 goal = playerCollider != null ? playerCollider.bounds.center : target.transform.position;
        float step = moveSpeed * Time.deltaTime;
        for (int i = 0; i < count; i++)
        {
            ParticleSystem.Particle particle = particles[i];
            particle.velocity = Vector3.zero;
            particle.position = Vector3.Lerp(particle.position, goal, step);
            if ((particle.position - goal).sqrMagnitude <= 1f)
            {
                particle.remainingLifetime = 0f;
            }

            particles[i] = particle;
        }

        system.SetParticles(particles, count);
    }

    void Finish()
    {
        if (!pooled)
        {
            Destroy(gameObject);
            return;
        }

        system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        gameObject.SetActive(false);
    }
}
