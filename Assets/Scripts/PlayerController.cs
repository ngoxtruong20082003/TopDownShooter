using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Character")]
    [SerializeField] private CharacterData character;
    private float moveSpeed ;

    [Header("References")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Gun gun;

    [Header("Loadout")]
    [SerializeField] private GunData[] loadout = new GunData[2];
    private int currentGunIndex;

    public GunData[] Loadout => loadout;
    public int CurrentGunIndex => currentGunIndex;

    [Header("Pickup")]
    [SerializeField] private float pickupRadius = 1.5f;
    [SerializeField] private LayerMask pickupLayer;
    [SerializeField] private GameObject gunPickupPrefab;
    private GunPickup nearestGunPickup;
    private GunPickup previousNearest;
    
    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 moveInput;
    private bool isShooting;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
    }

    private void Start()
    {
       if (character == null)
        {
            Debug.LogError("Character null");
            return;
        }

        moveSpeed = character.moveSpeed;

        var stats = GetComponent<PlayerStats>();
        if (stats != null)
            stats.Initialize(character);

        if(GameProgress.Instance != null && GameProgress.Instance.savedLoadout != null && GameProgress.Instance.savedLoadout.Length > 0)
        {
            RestoreLoadout(GameProgress.Instance.savedLoadout, GameProgress.Instance.savedGunIndex);
        }
        else if (character.startingGun != null && loadout != null && loadout.Length > 0)
        {
            loadout[0] = character.startingGun;
            EquipGunAt(0);
        }
    }

    private void Update()
    {
        AimToMouse();
        HandleGunSwitch();
        ScanForPickups();

        // Auto: giữ chuột bắn liên tục
        if (isShooting && gun != null && gun.Data != null && gun.Data.fireMode == FireMode.Auto)
        {
            gun.TryShoot();
        }

        //Phim E
        if(nearestGunPickup != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            AudioManager.Instance?.PlaySfx(AudioManager.Instance.gunPickup, 0.7f);
            TryPickup(nearestGunPickup.Data);
            Destroy(nearestGunPickup.gameObject);
            nearestGunPickup = null;
            previousNearest = null;
        }
    }

    private void HandleGunSwitch()
    {
        var kb = Keyboard.current;
        if (kb == null || loadout == null || loadout.Length == 0) return;

        if (kb.digit1Key.wasPressedThisFrame) EquipGunAt(0);
        else if (kb.digit2Key.wasPressedThisFrame) EquipGunAt(1);

        float scroll = Mouse.current != null ? Mouse.current.scroll.ReadValue().y : 0f;
        if (scroll != 0f)
        {
            int other = 1 - currentGunIndex;
            if (other >= 0 && other < loadout.Length && loadout[other] != null)
                EquipGunAt(other);
        }
    }

    public void EquipGunAt(int index)
    {
        if (loadout == null || index < 0 || index >= loadout.Length) return;
        if (loadout[index] == null) return;
        currentGunIndex = index;
        gun.EquipGun(loadout[index]);
    }
    private void FixedUpdate()
    {
        rb.velocity = moveInput * moveSpeed;
    }

    public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
        animator.SetBool("isRun", moveInput != Vector2.zero);
    }

    public void Attack(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            gun.TryShoot();
            isShooting = true;
        }
        if (context.canceled)
        {
            isShooting = false;
        }
    }

    private void AimToMouse()
    {
        Vector3 mousePos = Mouse.current.position.ReadValue();
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
        worldPos.z = 0f;

        spriteRenderer.flipX = worldPos.x < transform.position.x;
    }

    private void ScanForPickups()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, pickupRadius, pickupLayer);

        if(hits.Length == 0)
        {
            nearestGunPickup = null;
            return;
        }

         // Tìm pickup gần nhất
        GunPickup closest = null;
        float closestDist = float.MaxValue;

        for (int i = 0; i < hits.Length; i++)
        {
            GunPickup pickup = hits[i].GetComponent<GunPickup>();
            if (pickup == null) continue;

            float dist = Vector2.Distance(transform.position, pickup.transform.position);
            if (dist < closestDist)
            {
                closestDist = dist;
                closest = pickup;
            }
        }

        if(closest != previousNearest)
        {
            if (previousNearest != null)
                previousNearest.ShowPrompt(false);

            if (closest != null)
                closest.ShowPrompt(true);

             previousNearest = closest;
        }

       

        nearestGunPickup = closest;
    }

    private void DropGun(GunData data, Vector3 position)
    {
        if (gunPickupPrefab == null || data == null) return;

        Vector3 offset = (Vector3)Random.insideUnitCircle * 1.5f;
        GameObject obj = Instantiate(gunPickupPrefab, position + offset, Quaternion.identity);

        GunPickup pickup = obj.GetComponent<GunPickup>();
        if (pickup != null)
        {
            pickup.SetData(data);
        }
    }

    public void RestoreLoadout(GunData[] loadoutData, int gunIndex)
    {
        if(loadoutData == null || loadout == null)
            return;

        for(int i = 0; i < loadout.Length && i < loadoutData.Length; i++)
        {
            loadout[i] = loadoutData[i];
        }

        int idx = Mathf.Clamp(gunIndex, 0, loadout.Length - 1);
        if(loadout[idx] != null)
            EquipGunAt(idx);
    }

    public void TryPickup(GunData newGun)
    {
        if(newGun == null || loadout == null) return;

        //Neu da co san sung nay trong loadout -> bo qua, khong drop gi
        for(int i = 0; i < loadout.Length; i++)
        {
            if(loadout[i] == newGun) return;
        }

        //Co slot trong -> nhet vao
        for(int i = 0; i < loadout.Length; i++)
        {
            if(loadout[i] == null)
            {
                loadout[i] = newGun;
                EquipGunAt(i);
                return;
            }
        }

        //Het slot -> drop sung dang cam va thay
        DropGun(loadout[currentGunIndex], transform.position);
        loadout[currentGunIndex] = newGun;
        gun.EquipGun(newGun);
    }

}
