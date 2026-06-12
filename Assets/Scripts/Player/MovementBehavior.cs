using UnityEngine;
using UnityEngine.InputSystem;

public class MovementBehavior : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 12f;

    private InputAction moveAction;
    private InputAction sprintAction;
    private Rigidbody2D rb;
    private bool falling = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        moveAction   = InputSystem.actions.FindAction("Move");
        sprintAction = InputSystem.actions.FindAction("Sprint");

        if (moveAction   == null) Debug.LogError("Action 'Move' introuvable dans l'Input System.");
        if (sprintAction == null) Debug.LogError("Action 'Sprint' introuvable dans l'Input System.");
    }

    private void FixedUpdate()
    {
        float inputX   = moveAction.ReadValue<Vector2>().x;
        bool sprinting = sprintAction.ReadValue<float>() > 0.5f;

        rb.linearVelocity = new Vector2(
            inputX * moveSpeed * (sprinting ? 2f : 1f),
            rb.linearVelocity.y
        );

        if (rb.linearVelocity.y < 0)
            falling = true;
    }

    public bool IsFalling()            => falling;
    public void SetFalling(bool value) => falling = value;
}