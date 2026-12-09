using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class RotatingObstacle : MonoBehaviour
{
    public float rotationSpeed = 90f;

    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float newAngle = rb.rotation + (rotationSpeed * Time.fixedDeltaTime);
        rb.MoveRotation(newAngle); 
    }
}
