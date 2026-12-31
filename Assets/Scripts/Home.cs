using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;


public class Home : MonoBehaviour
{
    public GameObject difficultyPanel;
    public GameObject playBtn;
    public Sprite soundOn, soundOff;
    public Sprite soundEffectOn, soundEffectOff;
    public Button soundBtn;
    public Button soundEffectBtn;
    bool sound = false;
    bool soundEffect = false;

    public AudioSource background;
    public GameObject creditsUI;

    public TMP_InputField inputField;

    public GameObject leaderboardUI;

    bool showingMenu;
    public GameObject dropDownUI;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        difficultyPanel.SetActive(false);
        playBtn.SetActive(true);
        //sound = true;
        //soundEffect = true;
        music();
        SoundEffect();
        showingMenu = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void play()
    {
        difficultyPanel.SetActive(true);
        playBtn.SetActive(false);
        GameObject.Find("HomeLeaderboardUI").GetComponent<HomeLeaderboardUI>().playGame();

    }

    public void home()
    {
        SceneManager.LoadScene(0);
    }

    public void easy()
    {
        difficultyPanel.SetActive(false);
        gameManager.difficulty = 0;
        SceneManager.LoadScene(1);
    }
    public void med()
    {
        difficultyPanel.SetActive(false);
        gameManager.difficulty = 1;
        SceneManager.LoadScene(1);
    }
    public void hard()
    {
        difficultyPanel.SetActive(false);
        gameManager.difficulty = 2;
        SceneManager.LoadScene(1);
    }
    public void back()
    {
        difficultyPanel.SetActive(false);
        playBtn.SetActive(true);
    }

    public void music()
    {
        sound = !sound;
        if (sound)
        {
            //soundBtn.GetComponent<Image>().sprite = soundOn;
            //AudioListener.volume = 1;
            background.volume = 0.4f;
            gameManager.sound = true;
        }
        else
        {
            //soundBtn.GetComponent<Image>().sprite = soundOff;
            //AudioListener.volume = 0;
            background.volume = 0;
            gameManager.sound = false;
        }
    }
    public void SoundEffect()
    {
        soundEffect = !soundEffect;
        if (soundEffect)
        {
            soundEffectBtn.GetComponent<Image>().sprite = soundEffectOn;
            //AudioListener.volume = 1;
            gameManager.soundEffect = true;
        }
        else
        {
            soundEffectBtn.GetComponent<Image>().sprite = soundEffectOff;
            //AudioListener.volume = 0;
            gameManager.soundEffect = false;
        }
    }

    public void loadLvl(int i)
    {
        SceneManager.LoadScene(i);
    }

    public void OpenInstagram()
    {
        Application.OpenURL("https://www.instagram.com/maudesgames/");
    
    }

    public void OpenFacebook()
    {
        Application.OpenURL("https://www.facebook.com/MaudesGames/");
    }

    public void OpenWeb()
    {
        Application.OpenURL("https://maudesgames.com/");
    }
    public void OpenLinkedin()
    {
        Application.OpenURL("http://www.linkedin.com/in/maudenatasha");
    }

    public void openCredits()
    {
        creditsUI.SetActive(true);
    }

    public void closeCredits()
    {
        creditsUI.SetActive(false);
    }

    public void quizScene()
    {
        SceneManager.LoadScene(11);
    }

    public void Leaderboard()
    {
        leaderboardUI.SetActive(true);
    }

    public void CloseLeaderboard()
    {
        leaderboardUI.SetActive(false);
    }

    public void DropDown()
    {
        if (showingMenu)
        {
            dropDownUI.SetActive(false);
            showingMenu = false;
        }
        else
        {
            dropDownUI.SetActive(true);
            showingMenu = true;
        }
    }
}
