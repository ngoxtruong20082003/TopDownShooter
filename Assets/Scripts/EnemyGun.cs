using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyGun : MonoBehaviour
{

    [Header("Reference")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject bulletPrefab;

    [Header("Stats")]
    [SerializeField] private float fireRate = 1f;
    [SerializeField] private int damage = 1;

    private float lastFireTime;

    public void Aim(Vector2 direction)
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        firePoint.rotation = Quaternion.Euler(0, 0, angle);
    }

    public void Shoot(Vector2 direction)
    {
        if (Time.time - lastFireTime < 1f / fireRate) return;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        Bullet bulletScript = bullet.GetComponent<Bullet>();
        // bulletScript.SetOwnerTag("Enemy");
        if(bulletScript != null)
        {
            int scaledDmg = GameProgress.Instance != null
                ?GameProgress.Instance.ScaleDmg(damage)
                :damage;

            bulletScript.SetDirection(direction);
            bulletScript.SetDamage(scaledDmg, 0f, 1f); // Enemy không crit
            bulletScript.SetOwner(Team.Enemy);
        }
        
        lastFireTime = Time.time;
        AudioManager.Instance?.PlaySfx(AudioManager.Instance.gunShoot,0.2f);
    }

    public void ShootFan(Vector2[] directions)
    {
        AudioManager.Instance?.PlaySfx(AudioManager.Instance.gunShoot, 0.4f);

        foreach(var dir in directions)
        {
            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
            Bullet bs = bullet.GetComponent<Bullet>();
            if(bs != null)
            {
                int scaledDmg = GameProgress.Instance != null
                    ?GameProgress.Instance.ScaleDmg(damage)
                    :damage;
                bs.SetDirection(dir);
                bs.SetDamage(scaledDmg, 0f, 1f);
                bs.SetOwner(Team.Enemy);
            }
        }
        lastFireTime = Time.time;
    }
}
