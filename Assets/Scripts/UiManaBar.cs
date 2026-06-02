using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UiManaBar : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private Image manaBarFill;

    public void UpdateManaBar(int currentMana, int maxMana)
    {
        float manaPercentage = (float)currentMana / maxMana;
        manaBarFill.fillAmount = manaPercentage;
    }
}
