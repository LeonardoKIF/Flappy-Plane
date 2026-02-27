using UnityEngine;

public class DestroyPipe : MonoBehaviour
{
    public float limLeft = -10f;

    private void Update()
    {
        if (transform.position.x < limLeft)
        {
            Destroy(gameObject);
        }
    }
}
