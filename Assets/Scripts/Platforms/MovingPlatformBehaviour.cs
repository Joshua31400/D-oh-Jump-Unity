using UnityEngine;

public class MovingPlatformBehaviour : MonoBehaviour
{
    [SerializeField] private float speed = 2.5f;
    [SerializeField] private float range = 2f; 
    
    // Limit the screen width for a better renderer of moving platforms
    [SerializeField] private float screenLimitX = 4.0f; 

    private float startX;
    private float direction = 1f;
    private Rigidbody2D rb;

    private void Start()
    {
        startX = transform.position.x;
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        float nextX = transform.position.x + direction * speed * Time.fixedDeltaTime;

        // Half turn if the range is hit
        if (Mathf.Abs(nextX - startX) >= range || Mathf.Abs(nextX) > screenLimitX)
        {
            direction *= -1f;
            nextX = transform.position.x + direction * speed * Time.fixedDeltaTime; 
        }

        if (rb != null)
            rb.MovePosition(new Vector2(nextX, transform.position.y));
        else
            transform.position = new Vector3(nextX, transform.position.y, 0f);
    }
}