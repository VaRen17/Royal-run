using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] TMP_Text scoreBoard;
    [SerializeField] GameManager gameManager;

    int score;

    void Start()
    {
        score = int.Parse(scoreBoard.text);
    }

    public void IncreaseScore(int scoreToIncrease)
    {
        if (gameManager.GameOver) return;
        score += scoreToIncrease;
        scoreBoard.text = score.ToString();
    }
}
