using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyProjectile : MonoBehaviour
{
    public float speed = 5f;

    void Update()
    {
        // Projectile fall
        transform.Translate(Vector3.down * speed * Time.deltaTime);

        // Same as plateform destroyer, destroy object when out of camera range
        if (transform.position.y < Camera.main.transform.position.y - 10f)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            SceneManager.LoadScene("GameOver");
        }
        // If two projectile collide destruct both
        else if (collision.gameObject.CompareTag("Projectile")) 
        {
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}