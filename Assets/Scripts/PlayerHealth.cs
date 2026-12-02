using System;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D))]
public sealed class PlayerHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHealth = 3;
    [SerializeField, Min(0)] private float hitCooldown = 0.75f;
    [SerializeField] private float fallDeathY = -7f;

    public int MaxHealth => maxHealth;
    public int CurrentHealth { get; private set; }
    public bool IsDead => CurrentHealth == 0;
    public event Action Died;

    private Rigidbody2D body;
    private PlayerAudio sounds;
    private float nextHitTime;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        sounds = GetComponent<PlayerAudio>();
        CurrentHealth = maxHealth;
    }

    public bool ApplyChange(int amount)
    {
        if (IsDead || (amount < 0 && Time.time < nextHitTime))
            return false;

        int newHealth = Mathf.Clamp(CurrentHealth + amount, 0, maxHealth);
        if (newHealth == CurrentHealth)
            return false;

        CurrentHealth = newHealth;
        if (IsDead)
            FinishGame();
        else if (amount < 0)
            nextHitTime = Time.time + hitCooldown;

        return true;
    }

    private void FixedUpdate()
    {
        if (IsDead || body.position.y >= fallDeathY)
            return;

        CurrentHealth = 0;
        FinishGame();
    }

    private void FinishGame()
    {
        body.linearVelocity = Vector2.zero;
        body.simulated = false;
        if (sounds != null)
            sounds.PlayDeath();
        Died?.Invoke();
    }
}
