using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] int health = 50;
    [SerializeField] ParticleSystem hitParticles;

    [SerializeField] bool applyCameraShake;
    [SerializeField] bool applyPlayerCameraShake;
    CameraShake cameraShake;

    void Start()
    {
        cameraShake = Camera.main.GetComponent<CameraShake>();
    }

    void OnTriggerEnter2D(Collider2D other) // This method is called when another collider enters the trigger collider attached to the object. It checks if the other collider has a DamageDealer component, and if so, it takes damage, plays hit particles, and calls the Hit() method on the DamageDealer.
    {
        DamageDealer damageDealer = other.GetComponent<DamageDealer>();

        if (damageDealer != null)
        {
            TakeDamage(damageDealer.GetDamage());
            PlayHitParticles();
            damageDealer.Hit();
        }

        if (applyCameraShake)
        {
            cameraShake.Play();
        }

        if (applyPlayerCameraShake)
        {
            cameraShake.PlayPlayer();
        }
    }

    void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }

    void PlayHitParticles() // This method is responsible for playing the hit particles when the object takes damage. It checks if the hitParticles variable is not null, and if so, it instantiates the particle system at the object's position and destroys it after its duration plus its start lifetime.
    {
        if (hitParticles != null)
        {
            ParticleSystem particles = Instantiate(hitParticles, transform.position, Quaternion.identity);
            Destroy(particles, particles.main.duration + particles.main.startLifetime.constantMax);
        }
    }
}