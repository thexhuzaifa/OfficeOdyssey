using UnityEngine;

public class MovingObjects : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float moveSpeed = 2f;

    private Vector3 nextPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nextPosition = pointB.position;    
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, nextPosition, moveSpeed * Time.deltaTime);
        if (transform.position == nextPosition)
        {
            flip();
            nextPosition = (nextPosition == pointA.position ? pointB.position : pointA.position);
        }
    }

    void flip()
    {
        Vector3 ls = transform.localScale;
        ls.x = transform.localScale.x == ls.x * 1 ? ls.x * -1 : ls.x * 1;
        transform.localScale = ls;
    }
}
