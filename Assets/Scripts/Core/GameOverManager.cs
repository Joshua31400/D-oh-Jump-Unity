using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public Transform player;
    public Transform mainCamera;

    void Update()
    {
        // If the player passed 6 unity under the camera, change screen (die)
        if (player != null && player.position.y < mainCamera.position.y - 10f)
        {
            SceneManager.LoadScene("GameOver");
        }
    }
}