using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIGunSlot : MonoBehaviour
{
    [SerializeField] private Image IconImage;
    [SerializeField] private GameObject highlight;
    [SerializeField] private TMP_Text manaText;
    [SerializeField] private GameObject manaGroup;
    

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
            if(manaGroup != null) manaGroup.SetActive(false);
        }
        else
        {
            IconImage.enabled = true;
            IconImage.sprite = data.icon;

            if(manaGroup != null) manaGroup.SetActive(true);
            if(manaText != null) manaText.text = data.manaCost.ToString();
        }
    }

    public void SetActive(bool isActive)
    {
        highlight.SetActive(isActive);
    }
}
