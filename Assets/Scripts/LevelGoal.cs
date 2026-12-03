using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public sealed class LevelGoal : MonoBehaviour
{
    [SerializeField] private GameplayHUD hud;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Rigidbody2D body = other.attachedRigidbody;
        if (body != null && body.TryGetComponent(out PlayerHealth player) && !player.IsDead)
            hud.ShowVictory();
    }
}
