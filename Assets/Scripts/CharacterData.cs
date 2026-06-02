using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "CharacterData", menuName = "Character/CharacterData")]
public class CharacterData : ScriptableObject
{
    [Header("Info")]
    public string characterName;
    public Sprite portrait;
    public RuntimeAnimatorController animatorController;

    [Header("Stats")]
    public int maxHP = 6;
    public int maxMana = 200;
    public int maxArmor = 5;
    public int defense = 2;
    public float moveSpeed = 5f;

    [Header("Loadout")]
    public GunData startingGun;
}
