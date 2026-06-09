using UnityEngine;

public class ScoreTrigger : MonoBehaviour
{
    private ScoreIncScript scoreManager;
    private bool hasScored = false;

    void Start()
    {
        scoreManager = FindFirstObjectByType<ScoreIncScript>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasScored) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            hasScored = true;
            scoreManager.IncreaseScore();
        }
    }
}