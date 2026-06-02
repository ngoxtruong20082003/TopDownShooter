using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunPickup : MonoBehaviour
{
    [SerializeField] private GunData data;
    [SerializeField] private GameObject ePrompt;
    public GunData Data => data;
    // Start is called before the first frame update
    void Start()
    {
       UpdateSprite();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SetData(GunData newData)
    {
        data = newData;
        UpdateSprite();
    }

    private void UpdateSprite()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null && data != null)
        {
            sr.sprite = data.gunSprite;
        }
    }

    public void ShowPrompt(bool show)
    {
        if (ePrompt != null)
        {
            ePrompt.SetActive(show);
        }
    }
    
}
