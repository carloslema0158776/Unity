using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public sealed class PatrolEnemy : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float patrolDistance = 1.25f;
    [SerializeField, Min(0f)] private float speed = 1.6f;

    [SerializeField] private Collider2D leftBoundary;
    [SerializeField] private Collider2D rightBoundary;
    [SerializeField] private Sprite stompPuff;
    [SerializeField, Min(0f)] private float stompBounce = 5.5f;

    private Rigidbody2D body;
    private Collider2D hitbox;
    private bool defeated;
    private Vector2 origin;
    private float leftEdge;
    private float patrolWidth;
    private float distanceTraveled;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        origin = body.position;
        hitbox = GetComponent<Collider2D>();
        float halfWidth = hitbox.bounds.extents.x;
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
        if (defeated)
            return;

        distanceTraveled += speed * Time.fixedDeltaTime;
        float x = leftEdge + Mathf.PingPong(distanceTraveled, patrolWidth);
        body.MovePosition(new Vector2(x, origin.y));
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Rigidbody2D playerBody = other.attachedRigidbody;
        if (defeated || playerBody == null || !playerBody.TryGetComponent(out PlayerHealth player) || player.IsDead)
            return;

        float stompHeight = hitbox.bounds.center.y + hitbox.bounds.extents.y * .25f;
        if (playerBody.linearVelocity.y < -0.1f && other.bounds.min.y >= stompHeight)
        {
            defeated = true;
            hitbox.enabled = false;
            body.simulated = false;
            playerBody.linearVelocity = new Vector2(playerBody.linearVelocity.x, stompBounce);
            StartCoroutine(ShowPuff());
        }
        else
        {
            player.ApplyChange(-1);
        }
    }

    private IEnumerator ShowPuff()
    {
        var visual = GetComponentInChildren<SpriteRenderer>();
        if (visual != null && stompPuff != null)
        {
            visual.sprite = stompPuff;
            Vector3 size = Vector3.one * .35f;
            Color tint = visual.color;
            const float Duration = .24f;
            for (float elapsed = 0; elapsed < Duration; elapsed += Time.deltaTime)
            {
                float progress = elapsed / Duration;
                visual.transform.localScale = size * (1f + progress);
                tint.a = 1f - progress;
                visual.color = tint;
                yield return null;
            }
        }

        Destroy(gameObject);
    }
}
