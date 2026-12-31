using System.Collections;
using UnityEngine;

public class level4 : MonoBehaviour
{
    [SerializeField] private GameObject player1;
    public GameObject block;
    public GameObject block1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //StartCoroutine(wait());
        GameObject.Find("Player").GetComponent<playerMovement>().enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            GameObject.Find("Main Camera").GetComponent<camFollow>().enabled = true;
            GameObject.Find("Player1").SetActive(false);
            player1.SetActive(true);
            GameObject.Find("Player").GetComponent<playerMovement>().enabled = true;
            block.SetActive(false);
            block1.SetActive(false);
        }
    }

    /*IEnumerator wait()
    {
        yield return new WaitForSeconds(3f);
        GameObject.Find("Player").GetComponent<playerMovement>().enabled = false;
    }*/
}
