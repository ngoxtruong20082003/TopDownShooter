using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UiHpBar : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private Image hpBarFill;
   
   public void UpdateHpBar(int currentHp, int maxHp)
    {
        float hpPercentage = (float)currentHp / maxHp;
        hpBarFill.fillAmount = hpPercentage;
    }
}
