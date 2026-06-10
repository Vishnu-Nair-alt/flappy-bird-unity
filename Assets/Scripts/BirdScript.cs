using UnityEngine;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D rb;
    public float flapStrength = 5f;
    public UIManager uiManager;

    void Update()
    {
        if (uiManager.IsGameOver()) return;
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            rb.linearVelocity = Vector2.up * flapStrength;
        }
    }
       private void OnCollisionEnter2D(Collision2D collision)
    {
        uiManager.GameOver();
    }
}