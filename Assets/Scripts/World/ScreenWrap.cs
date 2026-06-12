using UnityEngine;

public class ScreenWrap : MonoBehaviour
{
    // Limit of X axe on screen, ajust depending on resolution
    public float screenEdgeX = 6f; 

    void Update()
    {
        Vector3 currentPosition = transform.position;

        // If bart go on right side, teleport on left
        if (currentPosition.x > screenEdgeX)
        {
            currentPosition.x = -screenEdgeX;
        }
        // Vice versa
        else if (currentPosition.x < -screenEdgeX)
        {
            currentPosition.x = screenEdgeX;
        }

        transform.position = currentPosition;
    }
}