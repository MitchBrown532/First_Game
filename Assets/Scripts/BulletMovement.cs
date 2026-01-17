using UnityEngine;

public class BulletMovement : MonoBehaviour
{
    [Header("Score")]
    public float speed = -20f;

    [Header("References")]
    public Rigidbody rb;

    void Start()
    {
        
    }

    void Update()
    {
        rb.linearVelocity = transform.right * speed;
        speed += Time.deltaTime * 1.25f;
    }
}
