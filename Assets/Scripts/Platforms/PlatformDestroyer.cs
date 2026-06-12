using UnityEngine;

public class PlatformDestroyer : MonoBehaviour
{
    private Transform mainCamera;

    void Start()
    {
        mainCamera = Camera.main.transform;
    }

    void Update()
    {
        if (transform.position.y < mainCamera.position.y - 10f)
        {
            Destroy(gameObject);
        }
    }
}