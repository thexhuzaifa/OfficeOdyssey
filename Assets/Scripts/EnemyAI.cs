using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Patrol")]
    public float moveSpeed = 2f;
    public float patrolDistance = 5f;

    private Vector3 startPosition;
    private bool movingRight = true;

    [Header("Detection")]
    public Transform player;
    public float detectionRange = 8f;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float shootInterval = 1.5f;

    private float shootTimer;

    Animator anim;

    private void Start()
    {
        startPosition = transform.position;
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        if (player == null)
            return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer <= detectionRange)
        {
            HandleAttack();
            anim.SetTrigger("run");
        }
        else
        {
            Patrol();
            anim.SetTrigger("idle");
        }
    }

    void Patrol()
    {
        if (movingRight)
        {
            transform.Translate(Vector2.right * moveSpeed * Time.deltaTime);

            if (transform.position.x >= startPosition.x + patrolDistance)
            {
                movingRight = false;
                Flip();
            }
        }
        else
        {
            transform.Translate(Vector2.left * moveSpeed * Time.deltaTime);

            if (transform.position.x <= startPosition.x - patrolDistance)
            {
                movingRight = true;
                Flip();
            }
        }
    }

    void HandleAttack()
    {
        // Face player
        if (player.position.x > transform.position.x && !movingRight)
        {
            movingRight = true;
            Flip();
        }
        else if (player.position.x < transform.position.x && movingRight)
        {
            movingRight = false;
            Flip();
        }

        shootTimer += Time.deltaTime;

        if (shootTimer >= shootInterval)
        {
            //Shoot();
            shootTimer = 0f;
        }
    }

    void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

        float dir = transform.localScale.x > 0 ? 1 : -1;

        bullet.GetComponent<Rigidbody2D>().linearVelocity =
            new Vector2(dir * 10f, 0);
        Destroy(bullet, 3f);
    }

    void Flip()
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}