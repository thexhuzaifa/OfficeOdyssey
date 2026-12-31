using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    [HideInInspector]
   public Box CurrentboxScript;
    public static GameController gc;

    public GameObject boxPrefab1, boxPrefab2, boxPrefab3, boxPrefab4, boxPrefab5, boxPrefab6;

    [SerializeField] private TextMeshProUGUI scoreTxt;
    int scoreCount;

    int moveCount;

    public GameObject Cam;

    bool canDrop;

    int count = 3;


    // Start is called before the first frame update
    void Awake()
    {
        if (gc == null)
        {
            gc = this;
        }

      
    }

    // Update is called once per frame
    void Update()
    {
        
        if (canDrop)
        {
            canDrop = false;
            CurrentboxScript.dropBox();            
        }
    }

    public void boxSpawner()
    {
        Invoke("spawnBox", 2);
    }

    void spawnBox()
    {
        int num = Random.Range(0, 5);

        if (num == 0)
        {
            GameObject box = Instantiate(boxPrefab1, this.transform.position, Quaternion.identity);
        }

        else if (num == 1)
        {
            GameObject box = Instantiate(boxPrefab2, this.transform.position, Quaternion.identity);
        }

        else if (num == 2)
        {
            GameObject box = Instantiate(boxPrefab3, this.transform.position, Quaternion.identity);
        }

        else if (num == 3)
        {
            GameObject box = Instantiate(boxPrefab4, this.transform.position, Quaternion.identity);
        }

        else if (num == 4)
        {
            GameObject box = Instantiate(boxPrefab5, this.transform.position, Quaternion.identity);
        }
        else if (num == 5)
        {
            GameObject box = Instantiate(boxPrefab6, this.transform.position, Quaternion.identity);
        }

    }

    public void ScoreIs()
    {
        scoreCount++;
        scoreTxt.text = "" + scoreCount;
    }

    public void MoveUpward()
    {
       
        moveCount++;
        if (moveCount == 3)
        {
            Cam.GetComponent<CamFollow>().targetPos.y += count;
            if (count <= 3)
            {
                count+=1;
            }
            moveCount = 0;
        }

    }

    public void Drop()
    {
        canDrop = true;
    }
}
