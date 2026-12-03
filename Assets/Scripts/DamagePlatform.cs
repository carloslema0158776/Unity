using UnityEngine;

[RequireComponent(typeof(HealthPickup))]
public sealed class DamagePlatform : MonoBehaviour
{
    private HealthPickup pickup;

    private void Awake() => pickup = GetComponent<HealthPickup>();

    private void OnCollisionEnter2D(Collision2D collision) => pickup.TryCollect(collision.collider);

    private void OnCollisionStay2D(Collision2D collision) => pickup.TryCollect(collision.collider);
}
