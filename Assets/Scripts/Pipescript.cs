using UnityEngine;

public class PipeMoveScript : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float deadZone = -15f;

    void Update()
    {
        // Move the whole pipe pair left
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;

        // If pipe reaches/passes X = -15, destroy it
        if (transform.position.x <= deadZone)
        {
            Destroy(gameObject);
        }
    }
}
