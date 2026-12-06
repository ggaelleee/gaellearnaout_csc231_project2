using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovingPlatform : MonoBehaviour
{
    [SerializeField, Min(0f)] private float travelDistance = 12f;
    [SerializeField, Min(0f)] private float speed = 1.5f;

    private Rigidbody2D body;
    private Vector2 startPosition;
    private float distanceTraveled;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        startPosition = body.position;
    }

    private void FixedUpdate()
    {
        distanceTraveled += speed * Time.fixedDeltaTime;
        float offset = Mathf.PingPong(distanceTraveled, travelDistance);
        body.MovePosition(startPosition + Vector2.right * offset);
    }
}