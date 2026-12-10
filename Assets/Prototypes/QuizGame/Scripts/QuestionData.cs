// QuestionData.cs
using UnityEngine;

[CreateAssetMenu(fileName = "Neue Frage", menuName = "Quiz/Frage")]
public class QuestionData : ScriptableObject
{
    [TextArea(2, 4)]
    public string questionText;

    [Tooltip("Genau drei Antwortmöglichkeiten")]
    public string[] answers = new string[3];

    [Range(0, 2)]
    public int correctAnswerIndex;

    private void OnValidate()
    {
        // Sorgt dafür, dass immer genau drei Antworten existieren
        if (answers == null || answers.Length != 3)
        {
            var fixedAnswers = new string[3];
            if (answers != null)
                for (int i = 0; i < Mathf.Min(3, answers.Length); i++)
                    fixedAnswers[i] = answers[i];
            answers = fixedAnswers;
        }
    }

    public string GetCorrectAnswerText() 
    {  
        return answers[correctAnswerIndex]; 
    }
}
