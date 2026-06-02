using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GunData", menuName = "Weapon/GunData")]
public class GunData : ScriptableObject
{

    public int id;
    
    [Header("Info")]
    public string gunName;
    public Sprite icon;
    public Sprite gunSprite;

    [Header("Stats")]
    public int damage = 1;
    public float fireRate = 0.1f;
    public int manaCost = 2;
    public float bulletSpeed = 10f;

    [Header("Critical Hit")]
    [Range(0f, 1f)]
    public float critChance = 0.05f; // 5% cơ hội chí mạng
    public float critMultiplier = 2f; // x2 sát thương khi chí mạng

    [Header("Accuracy")]
    public float maxSpreadAngle = 10f; // độ lệch tối đa
    public float accuracyDelay = 0.25f; // thời gian để reset chính xác

    [Header("Fire Mode")]
    public FireMode fireMode = FireMode.Auto;
    public int bulletsPerShot = 1; // số lượng đạn bắn ra mỗi lần
    public float multiShotSpreadAngle = 30f; // góc spread cho multi-shot
    public int burstCount = 3; // số lượng đạn trong một burst
    public float burstDelay = 0.1f; // thời gian giữa các đạn trong một burst

    [Header("References")]
    public GameObject bulletPrefab;



}

public enum FireMode
{
    Auto,      // giữ chuột bắn liên tục (AK, SMG)   
    Semi,      // click mới bắn (pistol)
    Shotgun,   // 1 click bắn nhiều viên xòe ra
    Burst,     // 1 click bắn 3 viên liên tiếp
   // Beam       // tia laser liên tục (sau này)
}
