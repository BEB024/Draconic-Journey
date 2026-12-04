using System.Collections;
using UnityEngine;

public class Shooter : MonoBehaviour
{
    [SerializeField] GameObject projectilePrefab;
    [SerializeField] float projectileSpeed = 10f;
    [SerializeField] float projectileLifetime = 5f;
    [SerializeField] float fireRate = 0.2f;

    public bool isFiring;
    Coroutine fireCoroutine; // Reference to the firing coroutine

    void Update()
    {
        Fire();
    }

    void Fire() // Method to handle firing logic
    {
        if (isFiring && fireCoroutine == null) // Start firing if the player is pressing the fire button and the coroutine is not already running
        {
            fireCoroutine = StartCoroutine(FireContinuously());
            // Start the firing coroutine if not already running
        }
        else if (!isFiring && fireCoroutine != null) // Stop firing if the player is not pressing the fire button
        {
            StopCoroutine(fireCoroutine);
            fireCoroutine = null;
        }
    }

    IEnumerator FireContinuously() // Coroutine to fire projectiles continuously
    {
        while (true)
        {
            GameObject projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);

            Rigidbody2D projectileRB = projectile.GetComponent<Rigidbody2D>();
            projectileRB.linearVelocityY = projectileSpeed;

            Destroy(projectile, projectileLifetime);

            yield return new WaitForSeconds(fireRate);
        }
    }
}
