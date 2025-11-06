using UnityEngine;

public class AnswerButton : MonoBehaviour
{
    public int answerIndex;
    private QuizManager quizManager;

    void Start()
    {
        quizManager = FindFirstObjectByType<QuizManager>(); // ✅ Updated API
    }

    void OnMouseDown()
    {
        if (quizManager != null)
        {
            quizManager.OnAnswerSelected(answerIndex);
        }
    }

    void Update()
    {
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.GetTouch(0).position);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.transform == transform && quizManager != null)
                {
                    quizManager.OnAnswerSelected(answerIndex);
                }
            }
        }
    }
}
