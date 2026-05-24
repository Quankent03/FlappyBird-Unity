using UnityEngine;

public class Pipe : MonoBehaviour
{
    public float speed = 2f;
    private float deadZone = -15f; // X position where the pipe should be destroyed

    void Update()
    {
        // Move pipe to the left
        transform.position += Vector3.left * speed * Time.deltaTime;

        // Destroy pipe if it goes off screen
        if (transform.position.x < deadZone)
        {
            Destroy(gameObject);
        }
    }
}
