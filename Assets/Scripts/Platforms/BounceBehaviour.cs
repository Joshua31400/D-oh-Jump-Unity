using UnityEngine;

public class BounceBehaviour : MonoBehaviour
{
    [SerializeField] private float bounceForce = 15f;

    public event System.Action OnPlayerBounced;

    private AudioSource bounceSound;

    private void Start()
    {
        bounceSound = GetComponent<AudioSource>();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (!other.gameObject.CompareTag("Player")) return;

        var movement = other.gameObject.GetComponent<MovementBehavior>();
        var rb       = other.gameObject.GetComponent<Rigidbody2D>();

        // Make bounce only if player is falling
        if (movement == null || !movement.IsFalling() || rb == null) return;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, bounceForce);
        movement.SetFalling(false);
        bounceSound?.Play();

        OnPlayerBounced?.Invoke();
    }
}