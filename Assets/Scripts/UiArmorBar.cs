using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UiArmorBar : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private Image armorBarFill;

    public void UpdateArmorBar(int currentArmor, int maxArmor)
    {
        float armorPercentage = (float)currentArmor / maxArmor;
        armorBarFill.fillAmount = armorPercentage;
    }
}
