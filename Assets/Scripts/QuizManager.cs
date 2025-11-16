using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuizManager : MonoBehaviour
{
    public static QuizManager Instance { get; private set; }

    [System.Serializable]
    public class QuizQuestion
    {
        [TextArea] public string question;
        public string[] options;     // 3 options is fine
        public int correctIndex;     // which option is correct (0,1,2)
    }

    [Header("Question Bank")]
    public QuizQuestion[] questions;    // fill in Inspector

    [Header("UI")]
    public GameObject panel;            // quiz panel
    public TextMeshProUGUI questionText;
    public Button[] optionButtons;      // 3 buttons
    public TextMeshProUGUI[] optionTexts;

    private Action<bool> onFinished;    // callback for correct/incorrect
    private QuizQuestion currentQuestion;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (panel != null)
            panel.SetActive(false);
    }

    public void AskRandomQuestion(Action<bool> callback)
    {
        if (questions == null || questions.Length == 0)
        {
            Debug.LogWarning("No quiz questions set up!");
            callback?.Invoke(true); 
            return;
        }

        onFinished = callback;

        int index = UnityEngine.Random.Range(0, questions.Length);
        currentQuestion = questions[index];

       
        panel.SetActive(true);
        questionText.text = currentQuestion.question;

        for (int i = 0; i < optionButtons.Length; i++)
        {
            int localIndex = i;

            if (i < currentQuestion.options.Length)
            {
                optionButtons[i].gameObject.SetActive(true);
                optionTexts[i].text = currentQuestion.options[i];

                // Clear old listeners
                optionButtons[i].onClick.RemoveAllListeners();
                optionButtons[i].onClick.AddListener(() => OnOptionSelected(localIndex));
            }
            else
            {
                optionButtons[i].gameObject.SetActive(false);
            }
        }
    }

    private void OnOptionSelected(int chosenIndex)
    {
        bool correct = (chosenIndex == currentQuestion.correctIndex);

        panel.SetActive(false);

        onFinished?.Invoke(correct);
        onFinished = null;
    }
}
