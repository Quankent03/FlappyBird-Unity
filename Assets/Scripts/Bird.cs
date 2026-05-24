using UnityEngine;

public class Bird : MonoBehaviour
{
    public float jumpForce = 5f;
    private Rigidbody2D rb;

    [Header("Audio")]
    public AudioSource flapAudioSource;
    public AudioSource hitAudioSource;
    public AudioSource dieAudioSource;

    private bool hasDied = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Ignore input if game is over
        if (GameManager.Instance.isGameOver) return;

        // Jump when Space or Left Click is pressed
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            rb.linearVelocity = Vector2.up * jumpForce;
            
            if (flapAudioSource != null)
            {
                flapAudioSource.Play();
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (hasDied) return;

        // If the bird hits anything (Pipe or Base), game over
        hasDied = true;
        
        if (hitAudioSource != null)
        {
            hitAudioSource.Play();
        }

        if (dieAudioSource != null)
        {
            dieAudioSource.PlayDelayed(0.3f); // Play die sound slightly after hit
        }

        GameManager.Instance.GameOver();
    }
}
