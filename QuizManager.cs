using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using TMPro;
using System.Collections.Generic;
using Unity.XR.CoreUtils;

[System.Serializable]
public class QuizQuestion
{
    public string question;
    public string[] options;
    public int correctAnswer;
}

public class QuizManager : MonoBehaviour
{
    [Header("AR Components")]
    public XROrigin xrOrigin;
    public ARPlaneManager planeManager;

    [Header("Quiz UI - 3D Text Objects")]
    public TextMeshPro questionText;
    public TextMeshPro[] optionTexts;
    public GameObject[] optionButtons;

    [Header("Visual Feedback")]
    public Material correctMaterial;
    public Material wrongMaterial;
    public Material defaultMaterial;

    [Header("Quiz Data")]
    public List<QuizQuestion> questions = new List<QuizQuestion>();

    private int currentQuestionIndex = 0;
    private int score = 0;
    private bool questionAnswered = false;
    private bool quizPlaced = false;
    private GameObject quizContainer;

    // ✅ Called when the game starts
    void Start()
{
    InitializeQuestions();
    CreateQuizUI();

    if (quizContainer != null)
    {
        quizContainer.SetActive(true);
        quizContainer.transform.position = new Vector3(0, 1.5f, 3); // 3m in front of camera
        quizContainer.transform.rotation = Quaternion.identity;
        DisplayQuestion(); // force show first question
    }
}

    // ✅ Creates a few default questions
    void InitializeQuestions()
    {
        if (questions.Count == 0)
        {
            questions.Add(new QuizQuestion
            {
                question = "What is the capital of France?",
                options = new string[] { "London", "Berlin", "Paris", "Madrid" },
                correctAnswer = 2
            });

            questions.Add(new QuizQuestion
            {
                question = "Which planet is known as the Red Planet?",
                options = new string[] { "Venus", "Mars", "Jupiter", "Saturn" },
                correctAnswer = 1
            });

            questions.Add(new QuizQuestion
            {
                question = "What is 7 × 8?",
                options = new string[] { "54", "56", "64", "48" },
                correctAnswer = 1
            });
        }
    }

    // ✅ Creates and organizes quiz UI
    void CreateQuizUI()
    {
        quizContainer = new GameObject("QuizContainer");

        if (questionText != null)
            questionText.transform.SetParent(quizContainer.transform, false);

        foreach (GameObject button in optionButtons)
        {
            if (button != null)
                button.transform.SetParent(quizContainer.transform, false);
        }
    }

    // ✅ Handles tap detection for placing quiz on plane
    void Update()
    {
        if (!quizPlaced && Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            Touch touch = Input.GetTouch(0);
            ARRaycastManager raycastManager = xrOrigin.GetComponent<ARRaycastManager>();
            if (raycastManager == null) return;

            List<ARRaycastHit> hits = new List<ARRaycastHit>();
            if (raycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
            {
                Pose hitPose = hits[0].pose;
                quizContainer.transform.position = hitPose.position;
                quizContainer.transform.rotation = Quaternion.LookRotation(Camera.main.transform.forward, Vector3.up);

                quizContainer.SetActive(true);
                quizPlaced = true;
                planeManager.enabled = false;

                DisplayQuestion();
            }
        }
    }

    // ✅ Displays the current question and options
    void DisplayQuestion()
    {
        if (currentQuestionIndex >= questions.Count)
        {
            ShowResults();
            return;
        }

        QuizQuestion currentQuestion = questions[currentQuestionIndex];
        questionText.text = currentQuestion.question;

        for (int i = 0; i < optionTexts.Length; i++)
        {
            if (i < currentQuestion.options.Length)
            {
                optionTexts[i].text = currentQuestion.options[i];
                optionButtons[i].SetActive(true);
                optionButtons[i].GetComponent<Renderer>().material = defaultMaterial;
            }
            else
            {
                optionButtons[i].SetActive(false);
            }
        }

        questionAnswered = false;
    }

    // ✅ Called when a button is tapped
    public void OnAnswerSelected(int answerIndex)
    {
        if (questionAnswered) return;
        questionAnswered = true;

        QuizQuestion currentQuestion = questions[currentQuestionIndex];

        if (answerIndex == currentQuestion.correctAnswer)
        {
            score++;
            optionButtons[answerIndex].GetComponent<Renderer>().material = correctMaterial;
        }
        else
        {
            optionButtons[answerIndex].GetComponent<Renderer>().material = wrongMaterial;
            optionButtons[currentQuestion.correctAnswer].GetComponent<Renderer>().material = correctMaterial;
        }

        Invoke("NextQuestion", 2f);
    }

    // ✅ Move to the next question
    void NextQuestion()
    {
        currentQuestionIndex++;
        DisplayQuestion();
    }

    // ✅ Show results at end of quiz
    void ShowResults()
    {
        questionText.text = $"Quiz Complete!\nScore: {score}/{questions.Count}";

        foreach (GameObject button in optionButtons)
        {
            button.SetActive(false);
        }
    }
}
