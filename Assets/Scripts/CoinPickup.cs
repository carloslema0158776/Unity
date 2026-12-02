using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D), typeof(Animator))]
public sealed class CoinPickup : MonoBehaviour
{
    private static readonly int Collected = Animator.StringToHash("Collected");
    [SerializeField] private AnimationClip pickupAnimation;
    private bool collected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.TryGetComponent(out Playercontroller player))
        {
            return;
        }

        collected = true;
        GetComponent<Collider2D>().enabled = false;
        player.CollectCoin();
        GetComponent<Animator>().SetTrigger(Collected);
        StartCoroutine(RemoveAfterAnimation());
    }

    private IEnumerator RemoveAfterAnimation()
    {
        yield return new WaitForSeconds(pickupAnimation.length);
        Destroy(gameObject);
    }
}
