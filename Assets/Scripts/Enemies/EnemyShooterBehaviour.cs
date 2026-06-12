using UnityEngine;

public class EnemyShooterBehaviour : MonoBehaviour
{
    public GameObject projectilePrefab;
    public float fireRate = 2.5f; 
    
    private float nextFireTime = 0f;
    
    private AudioSource shootSound; 

    private void Start()
    {
        shootSound = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        if (projectilePrefab != null)
        {
            Vector3 spawnPos = new Vector3(transform.position.x, transform.position.y - 0.8f, 0f);
            Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
            
            if (shootSound != null)
            {
                shootSound.Play();
            }
        }
    }
}