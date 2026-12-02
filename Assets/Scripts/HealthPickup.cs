using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public sealed class HealthPickup : MonoBehaviour
{
    [SerializeField] private int healthChange = 1;
    private bool consumed;

    private void OnTriggerEnter2D(Collider2D other) => TryCollect(other);

    public void TryCollect(Collider2D other)
    {
        Rigidbody2D body = other.attachedRigidbody;
        if (consumed || body == null || !body.TryGetComponent(out PlayerHealth player))
            return;

        if (player.ApplyChange(healthChange))
        {
            consumed = true;
            Destroy(gameObject);
        }
    }
}
