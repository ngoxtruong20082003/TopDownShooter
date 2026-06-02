using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    [SerializeField] private int amount = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerStats stats = other.GetComponent<PlayerStats>();
        if (stats != null)
        {
            stats.AddCoin(amount);
            AudioManager.Instance?.PlaySfx(AudioManager.Instance.coinPickup, 0.5f);
            Destroy(gameObject);
        }
    }
}
