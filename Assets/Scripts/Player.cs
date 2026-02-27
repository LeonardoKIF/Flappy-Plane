using UnityEngine;

public class Player : MonoBehaviour
{
    
    [SerializeField]
    private float jumpForce = 5f;

    #region ComponentsVariable
    [SerializeField]
    private Rigidbody2D playerRigidbody;
    [SerializeField]
    private AudioClip jumpSound;
    [SerializeField]
    private AudioClip hitSound;

    private AudioSource audioBox;
    #endregion

    private void Start()
    {
        audioBox = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            playerRigidbody.linearVelocity = Vector2.up * jumpForce;

            if (jumpSound != null) 
                audioBox.PlayOneShot(jumpSound);
        }

        float angle = Mathf.Clamp(playerRigidbody.linearVelocity.y * 10f, -90f, 30f);

        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (hitSound != null)
            audioBox.PlayOneShot(hitSound);

        FindAnyObjectByType<GameManager>().ShowGameOver();
    }
}
