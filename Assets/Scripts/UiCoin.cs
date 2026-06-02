using TMPro;
using UnityEngine;

public class UiCoin : MonoBehaviour
{
    [SerializeField] private TMP_Text coinText;

    public void UpdateCoin(int amount)
    {
        if (coinText != null)
            coinText.text = amount.ToString();
    }
}
