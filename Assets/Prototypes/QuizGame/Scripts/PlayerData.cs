using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Neuer Spieler", menuName = "Quiz/Spieler")]
public class PlayerData : ScriptableObject
{
    public string playerName = "Player A";
    public int lastGivenAnswerIndex = -1;
    public int points = 0;
    public AudioClip buzzerSound;

    public void AddPoints(int pointsToAdd) 
    {
        points += pointsToAdd;
    }

    public void ResetPoints() 
    {  
        points = 0; 
    }
}
