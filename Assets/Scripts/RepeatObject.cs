using UnityEngine;

public class RepeatObject : MonoBehaviour
{
    // move the object to right for infinity moving scenary
    private float width;

    [SerializeField]
    private Vector3 respawnPos;

    private void Start()
    {

        width = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    private void Update()
    {
        if(transform.position.x < respawnPos.x - width*2)
        {
            Vector3 respawn = new Vector3(width * 2, 0, 0);
            transform.position = (Vector3)transform.position + respawn;
        }
    }
}
