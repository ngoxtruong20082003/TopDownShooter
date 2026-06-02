using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIGunHud : MonoBehaviour
{
    [SerializeField] private UIGunSlot[] gunSlots;
    [SerializeField] private PlayerController player;


    // Update is called once per frame
    void Update()
    {
        var loadout = player.Loadout;
        int current= player.CurrentGunIndex;
        for(int i = 0; i < gunSlots.Length; i++ )
        {
            GunData data = (loadout != null && i < loadout.Length) ? loadout[i] : null;
            gunSlots[i].SetGun(data);
            gunSlots[i].SetActive(i == current);
        }
    }
    
}
