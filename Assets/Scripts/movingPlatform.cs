using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class movingPlatform : MonoBehaviour
{
    public enum MovementDirection { Horizontal, Vertical }
    public MovementDirection movementDirection = MovementDirection.Horizontal;

    public float speed = 2f;
    public float moveDistance = 3f;

    private Vector3 startPosition;

    private float timer = 0f;

    void Start()
    {
        startPosition = transform.position;
    }

    void FixedUpdate()
    {
        timer += Time.deltaTime;
        Vector3 newPosition = startPosition;

        float movement = Mathf.PingPong(timer * speed, moveDistance);

        if (movementDirection == MovementDirection.Horizontal)
        {
            newPosition.x += movement;
        }
        else // Vertical
        {
            newPosition.y += movement;
        }

        transform.position = newPosition;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Make the player a child of the platform
            collision.transform.SetParent(this.transform, true);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Unparent the player so they don't follow the platform anymore
            collision.transform.SetParent(null);
        }
    }
}
