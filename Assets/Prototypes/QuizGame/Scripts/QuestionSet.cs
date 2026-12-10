// QuestionSet.cs
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Neuer Fragenkatalog", menuName = "Quiz/Fragenkatalog")]
public class QuestionSet : ScriptableObject
{
    public string setName = "Allgemeinwissen";
    public List<QuestionData> questions = new List<QuestionData>();


    public QuestionData GetRandomQuestion() 
    {
        return questions[Random.Range(0, questions.Count)];
    }

}
