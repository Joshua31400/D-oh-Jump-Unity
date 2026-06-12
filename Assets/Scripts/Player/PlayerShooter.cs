using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooter : MonoBehaviour
{
    public GameObject rockPrefab;

    [SerializeField] private float shootCooldown = 0.4f;

    private float nextShootTime;

    void Update()
    {
        bool mouseShoot = Mouse.current != null &&
                          Mouse.current.leftButton.wasPressedThisFrame;

        bool spaceShoot = Keyboard.current != null &&
                          Keyboard.current.spaceKey.wasPressedThisFrame;

        bool upArrowShoot = Keyboard.current != null &&
                            Keyboard.current.upArrowKey.wasPressedThisFrame;

        if ((mouseShoot || spaceShoot || upArrowShoot) &&
            Time.time >= nextShootTime)
        {
            Shoot();
            nextShootTime = Time.time + shootCooldown;
        }
    }

    void Shoot()
    {
        if (rockPrefab != null)
        {
            Vector3 spawnPos = new Vector3(
                transform.position.x,
                transform.position.y + 1.2f,
                transform.position.z
            );

            Instantiate(rockPrefab, spawnPos, Quaternion.identity);
        }
    }
}