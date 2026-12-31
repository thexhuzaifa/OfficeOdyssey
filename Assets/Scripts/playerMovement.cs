using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;


public class playerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private float jumpForce;

    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;
    private bool isGrounded;

    private Rigidbody2D rb;
    private float horizontalMove;
    float ts;

    [SerializeField] private Animator anim;
    bool candoubleJump = false;

    [SerializeField] private bool fallingObs;
    [SerializeField] private GameObject obstacleSpawner;

    public AudioSource collectSound, hurtSound, gameWinSound, jumpSound;
    [SerializeField] private GameObject floatingText;

    

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ts = transform.localScale.x;
    }

    void Update()
    {
        if (gameManager.instance.canMove == false)
        {
            horizontalMove = 0;
            rb.linearVelocity = new Vector2(0, 0);
            return;
        }
            

        //horizontalMove = Input.GetAxisRaw("Horizontal");

        
        // Flip character based on direction
        if (horizontalMove > 0)
        {
            transform.localScale = new Vector3(ts, ts, ts); // face right       
        }
        else if (horizontalMove < 0)
        {
            transform.localScale = new Vector3(-ts, ts, ts); // face left           
        }

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);


        if (horizontalMove != 0 && isGrounded)
        {
            anim.SetBool("isRunning", true);
        }
        else
        {
            anim.SetBool("isRunning", false);
        }

        // Jump (simple)
        /*if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            jump();
            candoubleJump = true;
        }
        else if (Input.GetKeyDown(KeyCode.Space) && candoubleJump)
        {
            StartCoroutine(DoubleJumpFix());
            candoubleJump = false;
        }*/
        if (isGrounded && rb.linearVelocity.y <= 0.1f)
        {
            anim.SetBool("isJumping", false);
        }

        if (fallingObs && gameManager.difficulty>0)
        {
            if (transform.position.x >= 120 && transform.position.x <= 185)
            {
                if (!obstacleSpawner.activeSelf)
                    obstacleSpawner.SetActive(true);
            }
            else if (transform.position.x >= 270 && transform.position.x <= 335)
            {
                if (!obstacleSpawner.activeSelf)
                    obstacleSpawner.SetActive(true);
            }
            else
            {
                if (obstacleSpawner.activeSelf)
                    obstacleSpawner.SetActive(false);
            }
        }
        

    }
    System.Collections.IEnumerator DoubleJumpFix()
    {
        anim.SetBool("isJumping", false);
        yield return null; // wait 1 frame
        jump();
    }


    void jump()
    {
        playSound(jumpSound);
        anim.SetBool("isJumping", true);
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }

    void FixedUpdate()
    {
        if (gameManager.instance.IsGameOver)
            return;
        rb.linearVelocity = new Vector2(horizontalMove * moveSpeed, rb.linearVelocity.y);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "time")
        {
            setFloatingText("+5 sec", collision.transform, Color.green);
            playSound(collectSound);
            Destroy(collision.gameObject);
            gameManager.instance.updateCollectiblePoints(0);
        }
        if (collision.tag == "file")
        {
            setFloatingText("+1 points", collision.transform, Color.green);
            playSound(collectSound);
            Destroy(collision.gameObject);
            gameManager.instance.updateCollectiblePoints(1);
        }
        if (collision.tag == "obj1")
        {
            setFloatingText("+1 points", collision.transform, Color.green);
            playSound(collectSound);
            Destroy(collision.gameObject);
            gameManager.instance.updateCollectiblePoints(1);
            gameManager.instance.setObj1();
            
        }
        if (collision.tag == "obj2")
        {
            setFloatingText("+1 points", collision.transform, Color.green);
            playSound(collectSound);
            Destroy(collision.gameObject);
            gameManager.instance.updateCollectiblePoints(1);
            gameManager.instance.setObj2();
        }
        if (collision.tag == "die")
        {
            if (gameManager.instance.IsGameOver)
                return;

            playSound(hurtSound);
            gameManager.instance.GameOver();
        }
        if (collision.tag == "win")
        {
            playSound(gameWinSound);
            gameManager.instance.Complete();
        }
        if(collision.gameObject.tag == "obstacle")
        {
            setFloatingText("-5 effi", collision.transform, Color.red);
            playSound(hurtSound);
            gameManager.instance.updateEfficiency(5);
        }
        if (collision.gameObject.tag == "complete")
        {
            
            string playerName = PlayerPrefs.GetString("PlayerName6");

            //Debug.Log("Submitting Score: " + totalPoints * 5);
            //Debug.Log("Player Name: " + playerName);


            FirebaseLeaderboard.Instance.SubmitScore(gameManager.totalPoints * 5);
            //gameManager.totalPoints * 5,


            SceneManager.LoadScene(9);
        }
        if (collision.tag == "checkpoint")
        {
            gameManager.instance.checkPoints(collision.gameObject.transform.position);
            collision.gameObject.GetComponent<BoxCollider2D>().enabled = false;
            QuizManager.currentLevel = SceneManager.GetActiveScene().buildIndex;
        }
        if (collision.tag == "airport")
        {
            gameManager.instance.lvl1();
        }
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "obstacle")
        {
            setFloatingText("-5 effi", collision.transform, Color.red);
            playSound(hurtSound);
            Destroy(collision.gameObject);
            gameManager.instance.updateEfficiency(5);
        }
        if (collision.gameObject.tag == "block")
        {
            gameManager.instance.checkBlock();
            Debug.Log("collided");
        }
    }

    void playSound(AudioSource aud)
    {
        aud.Stop();
        aud.Play();
    }

    void setFloatingText(string s, Transform t, Color c)
    {
        GameObject ft = Instantiate(floatingText,
            new Vector2(transform.position.x, transform.position.y + 1), Quaternion.identity);
        ft.GetComponent<TextMeshPro>().text = s;
        ft.GetComponent<TextMeshPro>().color = c;
        Destroy(ft.gameObject, 1f);
    }

    public void rightDown()
    {
        horizontalMove = 1;
    }
    public void rightUp()
    {
        horizontalMove = 0;
    }
    public void leftDown()
    {
        horizontalMove = -1;
    }
    public void leftUp()
    {
        horizontalMove = 0;
    }
    public void jumpDown()
    {
        /*StartCoroutine(DoubleJumpFix());
        candoubleJump = false;*/

        if (isGrounded)
        {
            jump();
            candoubleJump = true;
        }
        else if (candoubleJump)
        {
            StartCoroutine(DoubleJumpFix());
            candoubleJump = false;
        }
    }
}