using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuizManager : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text questionText;
    public TMP_Text timerText;
    public TMP_Text correctText;
    public TMP_Text wrongText;

    public Button[] optionButtons;
    public TMP_Text[] optionTexts;

    [Header("Colors")]
    public Color correctColor = Color.green;
    public Color wrongColor = Color.red;
    public Color normalColor = Color.white;

    [Header("Quiz Settings")]
    public static int currentLevel = 1;
    public float totalTime = 90f;

    private float timer;

    private List<Question> levelQuestions = new List<Question>();
    private List<Question> unusedQuestions = new List<Question>();

    private Question currentQuestion;

    private int correctCount;
    private int wrongCount;

    public TMP_Text gameOverTxt;
    public GameObject gameOverUI;

    public TMP_Text titleTxt;
    public TMP_Text lvlTxt;
    public GameObject[] stars;
    public Sprite[] sprites;
    public Image img;
    public bool showTimer;
    public GameObject timerUI;

    int myLvl;
    public GameObject categoryUI;

    void Start()
    {
        

        LoadQuestions();
        ShowNextQuestion();

        UpdateUI();

        LevelUpdates();

        if (gameManager.instance)
        {
            timer = totalTime;
            showTimer = true;
        }
        else
        {
            showTimer = false;
            categoryUI.SetActive(true);
            
        }
    }

    void LevelUpdates()
    {
        if (gameManager.instance)
        {
            int sceneNo = gameManager.instance.currentSceneNo;
            currentLevel = sceneNo;
            Debug.Log(currentLevel);
            img.sprite = sprites[sceneNo - 1];
            lvlTxt.text = "Level " + sceneNo;
            switch (sceneNo)
            {
                case 1:
                    titleTxt.text = "The Hustle Years";
                    for (int i = 0; i < sceneNo; i++)
                    {
                        stars[i].SetActive(true);
                    }

                    break;
                case 2:
                    titleTxt.text = "Sales Break-In";
                    for (int i = 0; i < sceneNo; i++)
                    {
                        stars[i].SetActive(true);
                    }

                    break;
                case 3:
                    titleTxt.text = "Corporate Break-In";
                    for (int i = 0; i < sceneNo; i++)
                    {
                        stars[i].SetActive(true);
                    }

                    break;
                case 4:
                    titleTxt.text = "Team Builder";
                    for (int i = 0; i < sceneNo; i++)
                    {
                        stars[i].SetActive(true);
                    }

                    break;
                case 5:
                    titleTxt.text = "Compliance Command";
                    for (int i = 0; i < sceneNo; i++)
                    {
                        stars[i].SetActive(true);
                    }

                    break;
                case 6:
                    titleTxt.text = "Strategist Mode";
                    for (int i = 0; i < sceneNo; i++)
                    {
                        stars[i].SetActive(true);
                    }

                    break;
                case 7:
                    titleTxt.text = "Visionary Mode";
                    for (int i = 0; i < sceneNo; i++)
                    {
                        stars[i].SetActive(true);
                    }

                    break;
            }
        }
        
    }

    void Update()
    {
        if (showTimer)
        {
            timer -= Time.deltaTime;

            if (timer <= 0)
            {
                timer = 0;
                EndQuiz();
            }

            timerText.text = "" + Mathf.CeilToInt(timer).ToString();
        }
        
    }

    void LoadQuestions()
    {
        

        levelQuestions.Clear();

        foreach (Question q in QuizData.questions)
        {
            if (gameManager.instance)
            {
                if (q.level == currentLevel)
                {
                    levelQuestions.Add(q);
                }
            }
            else
            {
                //levelQuestions.Clear();
                if (myLvl > 0)
                {
                    if (q.level == myLvl)
                    {
                        levelQuestions.Add(q);
                    }
                }
                else
                    levelQuestions.Add(q);
            }
            
        }
        Debug.Log("Q level:" + myLvl);
        Debug.Log("Q size:" + levelQuestions.Count);

        unusedQuestions = new List<Question>(levelQuestions);
    }

    /*void ShowNextQuestion()
    {
        ResetButtonColors();

        if (unusedQuestions.Count <= 0)
        {
            unusedQuestions = new List<Question>(levelQuestions);
        }

        int randomIndex = Random.Range(0, unusedQuestions.Count);

        currentQuestion = unusedQuestions[randomIndex];

        unusedQuestions.RemoveAt(randomIndex);

        questionText.text = currentQuestion.question;

        for (int i = 0; i < optionTexts.Length; i++)
        {
            optionTexts[i].text = currentQuestion.options[i];

            int index = i;

            optionButtons[i].onClick.RemoveAllListeners();
            optionButtons[i].onClick.AddListener(() => SelectAnswer(index));
        }
    }*/
    void ShowNextQuestion()
    {
        ResetButtonColors();

        if (unusedQuestions.Count <= 0)
        {
            unusedQuestions = new List<Question>(levelQuestions);
        }

        int randomIndex = Random.Range(0, unusedQuestions.Count);

        if (unusedQuestions.Count <= 0) return;

        currentQuestion = unusedQuestions[randomIndex];

        unusedQuestions.RemoveAt(randomIndex);

        questionText.text = currentQuestion.question;

        // STORE CORRECT ANSWER
        string correctOption = currentQuestion.options[currentQuestion.correctAnswer];

        // CREATE TEMP LIST
        List<string> shuffledOptions = new List<string>(currentQuestion.options);

        // SHUFFLE OPTIONS
        for (int i = 0; i < shuffledOptions.Count; i++)
        {
            string temp = shuffledOptions[i];

            int random = Random.Range(i, shuffledOptions.Count);

            shuffledOptions[i] = shuffledOptions[random];

            shuffledOptions[random] = temp;
        }

        // FIND NEW CORRECT INDEX
        int newCorrectIndex = shuffledOptions.IndexOf(correctOption);

        // UPDATE QUESTION CORRECT INDEX
        currentQuestion.correctAnswer = newCorrectIndex;

        // ASSIGN BUTTON TEXTS
        for (int i = 0; i < optionTexts.Length; i++)
        {
            optionTexts[i].text = shuffledOptions[i];

            int index = i;

            optionButtons[i].onClick.RemoveAllListeners();

            optionButtons[i].onClick.AddListener(() => SelectAnswer(index));
        }
    }

    void SelectAnswer(int selectedIndex)
    {
        for (int i = 0; i < optionButtons.Length; i++)
        {
            optionButtons[i].interactable = false;
        }

        if (selectedIndex == currentQuestion.correctAnswer)
        {
            correctCount++;

            optionButtons[selectedIndex].GetComponent<Image>().color = correctColor;
        }
        else
        {
            wrongCount++;

            optionButtons[selectedIndex].GetComponent<Image>().color = wrongColor;

            optionButtons[currentQuestion.correctAnswer].GetComponent<Image>().color = correctColor;
        }

        UpdateUI();

        StartCoroutine(NextQuestionCoroutine());
    }

    IEnumerator NextQuestionCoroutine()
    {
        yield return new WaitForSeconds(1f);

        for (int i = 0; i < optionButtons.Length; i++)
        {
            optionButtons[i].interactable = true;
        }

        ShowNextQuestion();
    }

    void ResetButtonColors()
    {
        foreach (Button btn in optionButtons)
        {
            btn.GetComponent<Image>().color = normalColor;
        }
    }

    void UpdateUI()
    {
        correctText.text = "" + correctCount;
        wrongText.text = "" + wrongCount;
    }

    void EndQuiz()
    {
        enabled = false;
        gameOverUI.SetActive(true);
        gameOverTxt.text =
            "Correct : " + correctCount +
            "\nWrong : " + wrongCount;
    }

    public void sixtySec()
    {
        timer = 60;
        timerUI.SetActive(false);
        showTimer = true;
    }
    public void ninetySec()
    {
        timer = 90;
        timerUI.SetActive(false);
        showTimer = true;
        LoadQuestions();
        ShowNextQuestion();
    }
    public void hundredSec()
    {
        timer = 300;
        timerUI.SetActive(false);
        showTimer = true;
        LoadQuestions();
        ShowNextQuestion();
    }

    public void categories(int lvl)
    {
        myLvl = lvl;
        categoryUI.SetActive(false);
        timerUI.SetActive(true);
        LoadQuestions();
        ShowNextQuestion();
    }
}