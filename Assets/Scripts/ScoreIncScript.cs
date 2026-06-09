using UnityEngine;
using TMPro;

public class ScoreIncScript : MonoBehaviour
{
    public int score = 0;
    public TMP_Text scoreText;

    
    void Start()
    {
        scoreText.text = score.ToString();
    }

    [ContextMenu("INC_SCORE")]
    public void IncreaseScore()
    {
        score++;
        scoreText.text = score.ToString();
    }
}