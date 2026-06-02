using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIGunSlot : MonoBehaviour
{
    [SerializeField] private Image IconImage;
    [SerializeField] private GameObject highlight;
    

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetGun(GunData data)
    {
        if(data == null)
        {
            IconImage.enabled = false;
        }
        else
        {
            IconImage.enabled = true;
            IconImage.sprite = data.icon;
        }
    }

    public void SetActive(bool isActive)
    {
        highlight.SetActive(isActive);
    }
}
