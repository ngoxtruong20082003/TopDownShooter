using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ShopItemType{Gun, HealthPotion, ManaPotion, ArmorUpdate}
[CreateAssetMenu(fileName = "ShopItem", menuName = "Shop/ShopItem")]
public class ShopItem : ScriptableObject
{
    public int id;
    public string itemName;
    public Sprite icon;
    public int price = 10;
    public ShopItemType type;

    public GunData gunData;
    public int healAmount = 20;
    public int manaAmount = 30;
    public int armoBonus = 10;
}
