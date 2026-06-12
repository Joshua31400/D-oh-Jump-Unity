using UnityEngine;
using UnityEngine.InputSystem;

public enum Sense {
    Left,
    Right
}

public class PlayerSpriteManager : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite jumpSprite;
    [SerializeField] private Sprite fallSprite;

    private Sense _sense;
    private Rigidbody2D _rb;

    private void Start() {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void Update() 
    {
        UpdateSense(); 

        if (_rb.linearVelocity.y > 0) {
            spriteRenderer.sprite = jumpSprite;
        } else {
            spriteRenderer.sprite = fallSprite;
        }

        
        if (_sense == Sense.Right) 
        {
            spriteRenderer.flipX = false;
        }
        else if (_sense == Sense.Left) 
        {
            spriteRenderer.flipX = true;
        }
    }

    private void UpdateSense() 
    {
        float x = InputSystem.actions.FindAction("Move").ReadValue<Vector2>().x;
        
        if (x == 0) return;
        else if (x > 0) _sense = Sense.Right;
        else if (x < 0) _sense = Sense.Left;
    }
}