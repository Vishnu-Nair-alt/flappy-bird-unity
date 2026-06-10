using UnityEngine;

public class ScoreTrigger : MonoBehaviour
{
    private UIManager uiManager;

    void Start()
    {
        uiManager = FindAnyObjectByType<UIManager>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            uiManager.AddScore();
        }
    }
}