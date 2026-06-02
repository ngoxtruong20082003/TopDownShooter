using System.Collections;
using UnityEngine;

public class Gun : MonoBehaviour
{
    [SerializeField] private GunData data;
    [SerializeField] private Transform firePoint;
    [SerializeField] private SpriteRenderer gunRenderer;

    private PlayerStats playerStats;
    private float lastFireTime;
    private Vector2 aimDirection;

    // Cho PlayerController truy cap doc data (read-only)
    public GunData Data => data;

    void Awake()
    {
        playerStats = GetComponentInParent<PlayerStats>();
        ApplyGunVisual();
    }

    public void EquipGun(GunData newData)
    {
        if (newData == null || newData == data) return;
        data = newData;
        lastFireTime = 0f;
        StopAllCoroutines();
        ApplyGunVisual();
    }

    void ApplyGunVisual()
    {
        if (gunRenderer != null && data != null && data.gunSprite != null)
            gunRenderer.sprite = data.gunSprite;
    }

    void Update()
    {
        Aim();
    }


    void Aim()
    {
        Vector3 mousePos = UnityEngine.InputSystem.Mouse.current.position.ReadValue();
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
        worldPos.z = 0f;

        aimDirection = ((Vector2)(worldPos - firePoint.position)).normalized;

        float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        // Lật súng khi quay sang trái
        if (angle > 90f || angle < -90f)
            transform.localScale = new Vector3(1, -1, 1);
        else
            transform.localScale = new Vector3(1, 1, 1);
    }

  
    public void TryShoot()
    {
        if (Time.time - lastFireTime < data.fireRate) return;
        if (aimDirection == Vector2.zero) return;
        if (!playerStats.UseMana(data.manaCost)) return;

        AudioManager.Instance?.PlaySfx(AudioManager.Instance.gunShoot, 0.3f);

        switch (data.fireMode)
        {
            case FireMode.Auto:
            case FireMode.Semi:
                FireSingle();
                break;

            case FireMode.Shotgun:
                FireShotgun();
                break;

            case FireMode.Burst:
                StartCoroutine(FireBurst());
                break;
        }

        lastFireTime = Time.time;
    }

    void FireSingle()
    {
        SpawnBullet(ApplySpread(aimDirection, data.maxSpreadAngle));
    }

    void FireShotgun()
    {
        for (int i = 0; i < data.bulletsPerShot; i++)
        {
            SpawnBullet(ApplySpread(aimDirection, data.multiShotSpreadAngle));
        }
    }

    IEnumerator FireBurst()
    {
        for (int i = 0; i < data.burstCount; i++)
        {
            SpawnBullet(ApplySpread(aimDirection, data.maxSpreadAngle));
            yield return new WaitForSeconds(data.burstDelay);
        }
    }

    void SpawnBullet(Vector2 dir)
    {
        GameObject bullet = Instantiate(data.bulletPrefab, firePoint.position, Quaternion.identity);
        Bullet b = bullet.GetComponent<Bullet>();
        if (b != null)
        {
            b.SetDirection(dir);
            b.SetDamage(data.damage, data.critChance, data.critMultiplier);
            b.SetOwner(Team.Player);
        }
    }


    Vector2 ApplySpread(Vector2 direction, float spreadAngle)
    {
        if (spreadAngle <= 0f) return direction;

        float angle = Random.Range(-spreadAngle, spreadAngle);
        float rad = angle * Mathf.Deg2Rad;

        float cos = Mathf.Cos(rad);
        float sin = Mathf.Sin(rad);

        Vector2 newDir = new Vector2(
            direction.x * cos - direction.y * sin,
            direction.x * sin + direction.y * cos
        );

        return newDir.normalized;
    }
}
