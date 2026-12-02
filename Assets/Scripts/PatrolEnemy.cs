using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public sealed class PatrolEnemy : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float patrolDistance = 1.25f;
    [SerializeField, Min(0f)] private float speed = 1.6f;

    [SerializeField] private Collider2D leftBoundary;
    [SerializeField] private Collider2D rightBoundary;

    private Rigidbody2D body;
    private Vector2 origin;
    private float leftEdge;
    private float patrolWidth;
    private float distanceTraveled;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        origin = body.position;
        float halfWidth = GetComponent<Collider2D>().bounds.extents.x;
        leftEdge = leftBoundary != null
            ? Mathf.Min(origin.x, leftBoundary.bounds.max.x + halfWidth)
            : origin.x - patrolDistance;
        float rightEdge = rightBoundary != null
            ? Mathf.Max(origin.x, rightBoundary.bounds.min.x - halfWidth)
            : origin.x + patrolDistance;

        patrolWidth = rightEdge - leftEdge;
        distanceTraveled = origin.x - leftEdge;
    }

    private void FixedUpdate()
    {
        distanceTraveled += speed * Time.fixedDeltaTime;
        float x = leftEdge + Mathf.PingPong(distanceTraveled, patrolWidth);
        body.MovePosition(new Vector2(x, origin.y));
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.attachedRigidbody != null && other.attachedRigidbody.TryGetComponent(out PlayerHealth player))
        {
            player.ApplyChange(-1);
        }
    }
}
