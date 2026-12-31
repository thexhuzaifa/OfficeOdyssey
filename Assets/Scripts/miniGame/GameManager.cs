using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject gameoverUI;
    

    public void gameOver()
    {     
        gameoverUI.SetActive(true);
        Time.timeScale = 0;
    }

    public void restart(){
         Time.timeScale = 1;
        //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        gameManager.instance.restartMiniGame();
        
    }
  

    public void exxit(){
        //Time.timeScale = 1;
        gameManager.instance.QuitMiniGame();
    }
    
    public void restartQuiz()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void quitQuiz()
    {
        SceneManager.LoadScene(0);
    }
}
