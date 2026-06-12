using UnityEngine;

public class RockBehavior : MonoBehaviour
{
    public float speed = 15f;

    void Update()
    {
        // The rock go's up
        transform.Translate(Vector3.up * speed * Time.deltaTime);

        // Same as plateform destroyer, destroy object when out of camera range
        if (transform.position.y > Camera.main.transform.position.y + 10f)
        {
            Destroy(gameObject);
        }
    }
}