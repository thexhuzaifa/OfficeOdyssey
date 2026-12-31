using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Box : MonoBehaviour
{
    float speed = 2f;
    float newPos;
    bool canMove;

     Rigidbody2D rb;

    bool ignoreCollision;

    //AudioSource boxSound;

    public bool defaultBox;
    // Start is called before the first frame update
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        canMove = true;

        //boxSound = GameObject.Find("land").GetComponent<AudioSource>();
        
    }

    void LateUpdate()
    {
        GetComponent<SpriteRenderer>().sortingOrder = Mathf.RoundToInt(transform.position.y * 100);
        //GetComponent<SpriteRenderer>().sortingOrder = -300;
    }

    // Update is called once per frame
    void Update()
    {
        moveBox();
        /*if (Input.GetKey(KeyCode.Space))
        {
            dropBox();
        }*/

        if (Touchscreen.current != null &&
       Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            dropBox();
        }
    }

    private void moveBox()
    {
        if (canMove)
        {
            GameController.gc.CurrentboxScript = this;
            newPos += speed * Time.deltaTime;
            transform.position = new Vector2(Mathf.Sin(newPos) * 1.6f, transform.position.y);
        }
        
    }

    public void dropBox()
    {
        canMove = false;
        rb.gravityScale = UnityEngine.Random.Range(2, 4);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (ignoreCollision)
        {
            return;
        }

        if(collision.gameObject.tag == "box")
        {
            
            GameController.gc.boxSpawner();
            ignoreCollision = true;
            GameController.gc.ScoreIs();
            GameController.gc.MoveUpward();
            //boxSound.Play();
        }

        if (collision.gameObject.tag == "platform")
        {
            if (defaultBox)
            {
                //boxSound.Play();
                GameController.gc.boxSpawner();
                ignoreCollision = true;
                GameController.gc.ScoreIs();
                GameController.gc.MoveUpward();
            }

            else
            {
                GameObject.Find("GameManager").GetComponent<GameManager>().gameOver();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "die")
        {
            GameObject.Find("GameManager").GetComponent<GameManager>().gameOver();

        }
    }
}
