using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public sealed class PlayerAudio : MonoBehaviour
{
    [SerializeField] private AudioClip jump;
    [SerializeField] private AudioClip coin;
    [SerializeField] private AudioClip death;
    private AudioSource source;

    private void Awake() => source = GetComponent<AudioSource>();

    public void PlayJump() => Play(jump);
    public void PlayCoin() => Play(coin);
    public void PlayDeath() => Play(death);

    private void Play(AudioClip clip)
    {
        if (clip != null)
            source.PlayOneShot(clip);
    }
}
