using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class MiniGameTrigger : MonoBehaviour
{
    public string gameSceneName = "miniGame";
    public RawImage rawImage;
    public Texture minigame, quizgame;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (gameSceneName == "miniGame")
            {
                rawImage.GetComponent<RawImage>().texture = minigame;
            }
            else
            {
                rawImage.GetComponent<RawImage>().texture = quizgame;
            }

            gameManager.instance.miniSceneName = gameSceneName;
            gameManager.instance.MiniGame();
            Destroy(gameObject);
        }
    }

    
}