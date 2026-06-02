using UnityEngine;

public class ManaGemPickup : MonoBehaviour
{
    [SerializeField] private int amount = 5;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerStats stats = other.GetComponent<PlayerStats>();
        if (stats != null)
        {
            stats.AddMana(amount);
            AudioManager.Instance?.PlaySfx(AudioManager.Instance.gemPickup, 0.5f);
            Destroy(gameObject);
        }
    }
}
