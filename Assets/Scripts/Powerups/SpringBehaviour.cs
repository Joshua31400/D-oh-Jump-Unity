using UnityEngine;

public class SpringBehaviour : MonoBehaviour
{
    [SerializeField] private float boostForce = 28f;
    private AudioSource springSound;

    private void Start()
    {
        springSound = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Verify if is actualy bart who take the powerup.
        if (collision.gameObject.CompareTag("Player"))
        {
            var movement = collision.gameObject.GetComponent<MovementBehavior>();
            var rb = collision.gameObject.GetComponent<Rigidbody2D>();

            if (movement != null && rb != null)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, boostForce);
                movement.SetFalling(false);
                
                if (springSound != null) 
                {
                    springSound.Play();
                }
            }
        }
    }
}