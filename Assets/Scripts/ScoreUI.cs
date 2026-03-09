using UnityEngine;
using TMPro;

public class ScoreUI : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public string prefix = "Score: ";

    void Start()
    {
        UpdateScore(0);
    }

    public void UpdateScore(int newScore)
    {
        if (scoreText == null) return;
        scoreText.text = prefix + newScore.ToString();
    }
}
