using UnityEngine;

// Component subscribe to BonceBehaviour
[RequireComponent(typeof(BounceBehaviour))]
public class BreakablePlatformBehaviour : MonoBehaviour
{
    private void Start()
    {
        GetComponent<BounceBehaviour>().OnPlayerBounced += Break;
    }

    private void Break() => Destroy(gameObject);
}