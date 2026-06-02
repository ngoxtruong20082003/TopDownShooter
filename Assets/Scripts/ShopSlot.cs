using System.Collections;
using System.Collections.Generic;
using System.Data;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ShopSlot : MonoBehaviour
{
    [SerializeField] private int itemId;
    [SerializeField] private SpriteRenderer iconRenderer;
    [SerializeField] private TextMeshPro priceText;
    [SerializeField] private GameObject ePrompt;

    private ShopItem item;

    private bool playerInRange = false;
    private PlayerStats playerInside;
    private bool sold = false;

    void Start()
    {
        if(itemId == 0) return;
        if(GameRegistry.Instance != null)
            item = GameRegistry.Instance.Items.GetById(itemId);

        if(item == null)
        {
            Debug.LogWarning($"[ShopSlot] Khong tim thay item id {itemId}");
            gameObject.SetActive(false);
            return;
        }

        Refresh();
        ShowPrompt(false);
    }

    public void ShowPrompt(bool show)
    {
        if(ePrompt != null)
            ePrompt.SetActive(show && !sold);
    }

    void Update()
    {
        if(sold) return;
        if(!playerInRange) return;

        if(Keyboard.current.eKey.wasPressedThisFrame)
            TryBuy();
    }

    public void SetItem(ShopItem newItem)
    {
        item = newItem;
        Refresh();
    }

    private void Refresh()
    {
        //Debug.Log($"[ShopSlot] Refresh: item={item?.name}, priceText={priceText}, iconRenderer={iconRenderer} ");
        if(item == null)
        {
            gameObject.SetActive(false);
            return;
        }

        if(iconRenderer != null)
        {
            iconRenderer.sprite = item.icon;
        }

        if(priceText != null)
        {
            priceText.text = $"{item.price}c";
        }
    }

    private void TryBuy()
    {
        if(playerInside == null || item == null) return;

        if(playerInside.Coins < item.price)
        {
            //Debug.Log("[Shop] Khong du tien!!");
            Toast.Instance?.Show("Không đủ tiền!!");
            return;
        }

        playerInside.AddCoin(-item.price);

        switch(item.type)
        {
            case ShopItemType.Gun:
                var controller = playerInside.GetComponent<PlayerController>();
                if (controller != null && item.gunData != null)
                    controller.TryPickup(item.gunData);
                break;
            case ShopItemType.HealthPotion:
                playerInside.Heal(item.healAmount);
                break;
            case ShopItemType.ManaPotion:
                playerInside.AddMana(item.manaAmount);
                break;
            case ShopItemType.ArmorUpdate:
                playerInside.AddArmor(item.armoBonus);
                break;
        }

        sold = true;
        if(iconRenderer != null)
            iconRenderer.color = new Color(1,1,1,0.3f);
        
        if(priceText != null)
            priceText.text = "SOLD";
        ShowPrompt(false);
        Debug.Log($"[Shop] Mua {item.itemName} thanh cong");
    }

    public void SetItemById(int newId)
    {
        itemId = newId;
        if(GameRegistry.Instance != null)
            item = GameRegistry.Instance.Items.GetById(itemId);
        Refresh();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            playerInRange = true;
            playerInside = other.GetComponent<PlayerStats>();
            //Debug.Log("DaChamm");
            ShowPrompt(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            playerInRange = false;
            playerInside = null;
            ShowPrompt(false);
        }
    }
}
