using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using TMPro;


public class gameManager : MonoBehaviour
{
    [SerializeField] private Slider efficiencySlider;
    //[SerializeField] private
    private int collectiblePoints = 0;
    public static gameManager instance;
    [SerializeField] private float totalTime;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI collectibleText;
    [SerializeField] private TextMeshProUGUI efficiencyText;
    int buildIndex;

    public GameObject gameOverUI, pauseUI, completeUI;
    public string miniSceneName = "miniGame";

    public GameObject miniGameUI;
    [SerializeField] private GameObject[] objs;
    bool stopTime;

    float CPtime;
    Vector3 CPpos;

    [Header("Progression")]
    public List<string> progressionTexts;
    public GameObject progressionTextPanel;
    public TextMeshProUGUI progressionText;
    bool showingTxt;
    public float fadeDuration = 0.5f;
    public float visibleTime = 2f;

    [Header("Objectives")]
    public Image[] objective_tick;
    public GameObject block;
    public GameObject objectiveIncompletePanel;

    public float textPoint;
    Transform playerPos;
    int textIndex;
    public GameObject checkpointPanel;

    public bool canMove = true;

    [Header("Certificates")]
    public Sprite[] certificates;
    public string[] title;
    int certificateIndex;
    public Image certificate;
    public TextMeshProUGUI certificateText;

    int obj1Count = 0;
    int obj2Count = 0;

    public int obj1Total, obj2Total;

    public bool level1;
    public GameObject flashPanel;

    public GameObject introPanel;

    public static int difficulty;

    public GameObject med;
    public GameObject hard;
    public GameObject[] plats;

    public TextMeshProUGUI objectiveTxt, timeTxt, scoreTxt, itemTxt;

    public static int respawnCount;

    public GameObject respawnUI;

    public int currentSceneNo;

    public static bool sound;
    public static bool soundEffect;

    [Header("Dialogues")]
    public int maxDialogues;
    int currentDialogue;
    public GameObject dialoguePanel;
    bool showingDialogues;
    public Image dialogueImg;
    public TextMeshProUGUI dialogueTxt;
    public string[] dialogues;
    public Sprite[] dialogueSprite;

    bool showingIntro;

    public AudioSource background, collect, hurt, win, jump;

    public Sprite soundOn, soundOff;
    public Sprite soundEffectOn, soundEffectOff;
    public Button soundBtn;
    public Button soundEffectBtn;

    public static int totalPoints = 0;

    private bool isPaused = false;
    public Image pauseBtn;
    public Sprite pauseImg, resumeImg;

    public static int count = 0;
    public bool IsGameOver { get; private set; } = false;


    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        IsGameOver = false;

        showingDialogues = true;
        currentDialogue = 0;

        checkSound();

        efficiencySlider.maxValue = 100;
        efficiencySlider.value = 100;
        buildIndex = SceneManager.GetActiveScene().buildIndex;
        gameOverUI.SetActive(false);
        respawnUI.SetActive(false);
        pauseUI.SetActive(false);
        completeUI.SetActive(false);
        Time.timeScale = 1;
        stopTime = false;
        playerPos= GameObject.Find("Player").transform;
        CPpos = playerPos.position;
        CPtime = totalTime;
        textPoint = playerPos.position.x + 50;
        textIndex = 0;
        GameObject.Find("Player").GetComponent<playerMovement>().enabled = false;
        stopTime = true;

        if (level1)
        {
            GameObject.Find("Main Camera").GetComponent<camFollow>().enabled = false;
            CPpos = new Vector3(-5f, 0, 0);
        }

        if (difficulty == 0)
        {
            totalTime = 150;
        }
        else if (difficulty == 1)
        {
            totalTime = 120;
            med.SetActive(true);
        }
        else
        {
            totalTime = 90;
            med.SetActive(true);
            hard.SetActive(true);
        }

        if(plats.Length > 1)
            plats[difficulty].SetActive(true);

        currentSceneNo = SceneManager.GetActiveScene().buildIndex;
    }

    // Update is called once per frame
    void Update()
    {
        if (showingDialogues)
        {
            if (currentDialogue > maxDialogues)
            {
                showingDialogues = false;
                StartCoroutine(fadeOut(dialoguePanel));
                return;
            }
            dialogueImg.sprite = dialogueSprite[currentDialogue];
            dialogueTxt.text = dialogues[currentDialogue];

            /*if (Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0))
            {
                currentDialogue++;
            }*/
            // Mobile touch input           
            if (Touchscreen.current != null &&
    Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
            {
                currentDialogue++;
            }

        }

        

        if (!stopTime)
            totalTime -= Time.deltaTime;

        if (totalTime <= 0 && !stopTime)
        {
            GameOver();
            stopTime = true;
        }

        timerText.text = "" + (int)(totalTime);

        /*if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (pauseUI.activeSelf)
            {
                pauseUI.SetActive(false);
                Time.timeScale = 1;
            }
            else
            {
                pauseUI.SetActive(true);
                Time.timeScale = 0;
            }
                    
        }*/
        
        if(playerPos.position.x >= textPoint)
        {
            showNextText();
        }

        if (objective_tick.Length == 3)
        {
            if (playerPos.position.x >= 250)
            {
                objective_tick[2].gameObject.SetActive(true);
            }
        }

    }

   public void updateEfficiency(int value)
    {
        efficiencySlider.value -= value;
        if (efficiencySlider.value < 0)
        {
            efficiencySlider.value = 0;
        }
        if (efficiencySlider.value <= 0)
        {
            GameOver();
        }
        efficiencyText.text = "Efficiency: " + efficiencySlider.value + "/100";
    }
    
   public void updateCollectiblePoints(int value)
    {
        if (value == 0)
        {
            totalTime += 5;
        }
        collectiblePoints += value;
        totalPoints += value;
        collectibleText.text = "" + collectiblePoints;
        if (level1)
        {
            if (collectiblePoints >= 5)
            {
                markObjective(0);
            }
            if (collectiblePoints >= 35)
            {
                markObjective(1);
            }
        }
        
    }

    public void setObj1()
    {
        obj1Count++;
        if (obj1Count >= obj1Total)
        {
            markObjective(0);
        }
        //Debug.Log(obj1Count);
    }

    public void setObj2()
    {
        obj2Count++;
        if (obj2Count >= obj2Total)
        {
            markObjective(1);
        }
    }

    public void Resume()
    {
        Time.timeScale = 1;
        pauseUI.SetActive(false);
    }
    public void Restart()
    {
        IsGameOver = false;
        if (respawnCount <= 5)
        {
            GameObject.Find("Player").transform.position = CPpos;
            totalTime = CPtime;
            efficiencySlider.value = 100;
            efficiencyText.text = "Efficiency: " + efficiencySlider.value + "/100";
        }
        else
        {
            respawnCount = 0;
            SceneManager.LoadScene(1);
            totalPoints = 0;
        }
        Time.timeScale = 1;
        
        gameOverUI.SetActive(false);
        respawnUI.SetActive(false);
        stopTime = false;
        //SceneManager.LoadScene(buildIndex);

    }
    public void Menu()
    {
        SceneManager.LoadScene(0);
        totalPoints = 0;
        respawnCount = 0;
        stopTime = false;
    }

    public void Exit()
    {
        Application.Quit();
    }

    public void nextLevel()
    {
        SceneManager.LoadScene(buildIndex + 1);
    }
    public void Complete()
    {
        completeUI.SetActive(true);
        // Level finished: a natural break for an interstitial (cooldown in AdsConfig).
        AdsManager.OnLevelComplete();
        objectiveTxt.text = objective_tick.Length + "/" + objective_tick.Length;
        timeTxt.text = (int)totalTime + " sec";
        scoreTxt.text = "" + collectiblePoints * 5;
        itemTxt.text = "" + collectiblePoints;
    }
    public void GameOver()
    {
        if (IsGameOver)
            return;

        IsGameOver = true;

        
        
        
        respawnCount++;
        if (respawnCount > 5)
        {
            gameOverUI.SetActive(true);
            respawnUI.SetActive(false);

            string playerName = PlayerPrefs.GetString("PlayerName6");

            Debug.Log("Submitting Score: " + totalPoints * 5);
            Debug.Log("Player Name: " + playerName);


            FirebaseLeaderboard.Instance.SubmitScore(totalPoints * 5);
            //totalPoints * 5,

        }
        else
        {
            gameOverUI.SetActive(false);
            respawnUI.SetActive(true);
            FirebaseLeaderboard.Instance.SubmitScore(gameManager.totalPoints * 5);
        }

        count++;
        Time.timeScale = 0f;

        // Out of respawns: offer one more life for a rewarded ad (opt-in button,
        // only shown while a rewarded ad is ready).
        if (respawnCount > 5)
        {
            RewardedContinueButton.Offer(gameOverUI, "Restart", () =>
            {
                respawnCount = 5; // Restart() then respawns at the last checkpoint
                Restart();
            });
        }

        // Interstitial on the respawn / game over screen. Works in every level now
        // (before, only level 1 had the "Ads" object, so levels 2-7 never showed ads).
        AdsManager.OnGameOver();
    }

    public void restartMiniGame()
    {
        Time.timeScale = 1;
        //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        StartCoroutine(RestartRoutine());

    }
    IEnumerator RestartRoutine()
    {
        Scene miniScene = SceneManager.GetSceneByName(miniSceneName);

        if (miniScene.isLoaded)
        {
            SceneManager.SetActiveScene(SceneManager.GetActiveScene()); // switch away
            yield return SceneManager.UnloadSceneAsync(miniSceneName);
        }

        yield return new WaitForSeconds(0.1f); // stability delay

        yield return SceneManager.LoadSceneAsync(miniSceneName, LoadSceneMode.Additive);

        Scene newScene = SceneManager.GetSceneByName(miniSceneName);
        SceneManager.SetActiveScene(newScene);
    }

    public void MiniGame()
    {
        StartCoroutine(LoadMiniGame());
        stopTime = true;
    }

    IEnumerator LoadMiniGame()
    {
        AsyncOperation load = SceneManager.LoadSceneAsync(miniSceneName, LoadSceneMode.Additive);
        yield return load;

        Scene miniScene = SceneManager.GetSceneByName(miniSceneName);
        SceneManager.SetActiveScene(miniScene); // ? NOW it works

        miniGameUI.SetActive(true);
        //GetComponent<BoxCollider2D>().enabled = false;

        for (int i = 0; i < objs.Length; i++)
        {
            objs[i].SetActive(false);
        }
    }

    public void QuitMiniGame()
    {
        Time.timeScale = 1;
        stopTime = false;
        StartCoroutine(QuitRoutine());
    }

    IEnumerator QuitRoutine()
    {
        // ?? Switch back to main scene first
        //Scene mainScene = SceneManager.GetSceneByName("MainScene"); // change name if needed
        //SceneManager.SetActiveScene(mainScene);

        // ?? Unload mini game
        Scene miniScene = SceneManager.GetSceneByName(miniSceneName);
        if (miniScene.isLoaded)
        {
            yield return SceneManager.UnloadSceneAsync(miniSceneName);
        }

        // ?? Optional: hide UI or re-enable main game objects
        // e.g.
         miniGameUI.SetActive(false);
        // mainPlayer.SetActive(true);
        for (int i = 0; i < objs.Length; i++)
        {
            objs[i].SetActive(true);
        }
        
    }

    public void checkPoints(Vector3 pos)
    {
        CPpos = pos;
        CPtime = totalTime;
        canMove = false;
        stopTime = true;
        certificate.sprite = certificates[certificateIndex];
        certificateText.text = title[certificateIndex];
        certificateIndex++;
        StartCoroutine(fadeIn(checkpointPanel));
    }

    public void closeCheckpoint()
    {
        StartCoroutine(fadeOut(checkpointPanel));
    }

    public void showNextText()
    {
        if (!showingTxt)
        {      
            //showingTxt = true;
            textPoint += 50;
            progressionText.text = progressionTexts[textIndex];
            textIndex++;
            showingTxt = true;
            StartCoroutine(textCoroutine(progressionTextPanel));           
        }
        
    }

    IEnumerator textCoroutine(GameObject panel)
    {
        Debug.Log("started objective not complete");
        panel.SetActive(true);
        // FADE IN
        CanvasGroup panelCG = panel.GetComponent<CanvasGroup>();
        float time = 0;
      
        while (time < fadeDuration)
        {
            time += Time.deltaTime;

            panelCG.alpha = Mathf.Lerp(0, 1, time / fadeDuration);

            yield return null;
        }

        panelCG.alpha = 1;

        yield return new WaitForSeconds(visibleTime);

        // FADE OUT
        time = 0;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;

            panelCG.alpha = Mathf.Lerp(1, 0, time / fadeDuration);

            yield return null;
        }

        panelCG.alpha = 0;

        panel.SetActive(false);
        showingTxt = false;
        canMove = true;
        stopTime = false;
    }

    public void markObjective(int index)
    {
        objective_tick[index].gameObject.SetActive(true);
    }

    public void checkBlock()
    {
        bool check = false;
        for(int i = 0; i < objective_tick.Length; i++)
        {
            check = objective_tick[i].IsActive();
            if (check == false)
            {
                break;
            }
        }
        if (check)
        {
            block.SetActive(false);
        }
        else
        {
            if (!showingTxt)
            {
                showingTxt = true;
                StartCoroutine(textCoroutine(objectiveIncompletePanel));
                Debug.Log("entered objective not completed");
            }
        }
    }

    public void Intro()
    {
        showingIntro = true;
        StartCoroutine(fadeOut(introPanel));
    }

    IEnumerator fadeOut(GameObject panel)
    {
        
        float time = 0;
        time = 0;
        CanvasGroup panelCG = panel.GetComponent<CanvasGroup>();
        while (time < fadeDuration)
        {
            time += Time.deltaTime;

            panelCG.alpha = Mathf.Lerp(1, 0, time / fadeDuration);

            yield return null;
        }

        panelCG.alpha = 0;
        panel.SetActive(false);
        if (showingIntro)
        {
            
            stopTime = false;
            GameObject.Find("Player").GetComponent<playerMovement>().enabled = true;
            canMove = true;
        }
        showingDialogues = false;

    }

    IEnumerator fadeIn(GameObject panel)
    {
        panel.SetActive(true);
        // FADE IN
        CanvasGroup panelCG = panel.GetComponent<CanvasGroup>();
        float time = 0;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;

            panelCG.alpha = Mathf.Lerp(0, 1, time / fadeDuration);

            yield return null;
        }

        panelCG.alpha = 1;
    }

    public void lvl1()
    {
        StartCoroutine(fadeInOut(flashPanel));
    }

    IEnumerator fadeInOut(GameObject panel)
    {        
        panel.SetActive(true);
        // FADE IN
        CanvasGroup panelCG = panel.GetComponent<CanvasGroup>();
        float time = 0;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;

            panelCG.alpha = Mathf.Lerp(0, 1, time / fadeDuration);

            yield return null;
        }

        panelCG.alpha = 1;

        yield return new WaitForSeconds(1);

        GameObject.Find("Main Camera").GetComponent<camFollow>().enabled = true;
        GameObject.Find("Player").transform.position = new Vector3(0, 0, 0);

        // FADE OUT
        time = 0;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;

            panelCG.alpha = Mathf.Lerp(1, 0, time / fadeDuration);

            yield return null;
        }

        panelCG.alpha = 0;

        panel.SetActive(false);
        


    }

    public void checkSound()
    {
        if (sound)
        {
            soundBtn.GetComponent<Image>().sprite = soundOn;
            
        }
        else
        {
            soundBtn.GetComponent<Image>().sprite = soundOff;
     
        }
        if (soundEffect)
        {
            soundEffectBtn.GetComponent<Image>().sprite = soundEffectOn;
            
        }
        else
        {
            soundEffectBtn.GetComponent<Image>().sprite = soundEffectOff;
            
        }
        if (sound)
        {
            background.volume = 0.4f;
        }
        else
        {
            background.volume = 0;
        }

        if (soundEffect)
        {
            collect.volume = 0.3f;
            win.volume = 0.3f;
            hurt.volume = 0.3f;
            jump.volume = 0.3f;
        }
        else
        {
            collect.volume = 0;
            win.volume = 0;
            hurt.volume = 0;
            jump.volume = 0;
        }
    }

    public void music()
    {
        sound = !sound;
        checkSound();
        Debug.Log("clicked");
    }
    public void SoundEffect()
    {
        soundEffect = !soundEffect;
        checkSound();
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(0);
        totalPoints = 0;
    }

    public void nextDialogue()
    {
        currentDialogue++;
    }

    public void TogglePause()
    {
        if (isPaused)
        {
            // Resume the game
            Time.timeScale = 1f;
            isPaused = false;
            pauseBtn.sprite = pauseImg;
        }
        else
        {
            // Pause the game
            Time.timeScale = 0f;
            isPaused = true;
            pauseBtn.sprite = resumeImg;
        }
    }
}
