using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private float speed = 3f;
    [SerializeField] protected int maxHP = 10;
    [SerializeField] private Transform playerAimPoint;
    [SerializeField] private float stoppingDistance = 1.5f;

    protected Rigidbody2D rb;
    protected int currentHP;
    protected Transform player;

    protected Animator animator;
    private Collider2D enemyCollider;

    protected bool isDead = false;

    private EnemyAIPath aiPath;

    //--sua--
    // State machine dạng class (thay cho enum cũ)
    protected EnemyStateMachine machine;
    public EnemyIdleState   IdleState   { get; private set; }
    public EnemyChaseState  ChaseState  { get; private set; }
    public EnemyAttackState AttackState { get; private set; }
    public EnemyDeadState   DeadState   { get; private set; }
    //------------

    [SerializeField] private EnemyGun gun;
    private Vector2 moveDir;
    private bool overrideVelocity = false;

    [Header("Loot Drop")]
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private GameObject manaGemPrefab;
    [Range(0f, 1f)] [SerializeField] private float coinDropChance = 1f;
    [Range(0f, 1f)] [SerializeField] private float manaGemDropChance = 1f;
    [SerializeField] private int coinMin = 1;
    [SerializeField] private int coinMax = 3;
    [SerializeField] private int manaGemMin = 1;
    [SerializeField] private int manaGemMax = 1;
    [SerializeField] private float dropSpread = 0.4f;

    [SerializeField] private GameObject gunPickupPrefab;

    public bool aiEnabled = true;

    public event System.Action<Enemy> OnDied;

    [System.Serializable]
    public class GunDrop
    {
        public GunData gunData;
        [Range(0f, 1f)] public float dropChance = 0.1f;
    }
    [SerializeField] private GunDrop[] gunDrops;
  

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
        enemyCollider = GetComponent<Collider2D>();
        aiPath = GetComponent<EnemyAIPath>();
    }

    // Start is called before the first frame update
    protected virtual void Start()
    {
        if(GameProgress.Instance != null)
            maxHP = GameProgress.Instance.ScaleHp(maxHP);

        currentHP = maxHP;
        
        var playerObj = GameObject.FindGameObjectWithTag("Player");
        if(playerObj != null)
        {
            player = playerObj.transform;
            playerAimPoint = playerObj.transform.Find("AimPoint");
        }

        //--sua--
        // Tạo state machine + 4 state, rồi khởi động ở Idle.
        // Đặt ở Start() (không phải Awake) vì cần player đã được tìm xong.
        machine = new EnemyStateMachine();
        IdleState   = new EnemyIdleState(this, machine);
        ChaseState  = new EnemyChaseState(this, machine);
        AttackState = new EnemyAttackState(this, machine);
        DeadState   = new EnemyDeadState(this, machine);
        machine.Initialize(IdleState);
        //------------
    }

    //--sua--
    // Update() chỉ chuyển tiếp cho state hiện tại. Mọi logic nằm trong các file state.
    protected virtual void Update()
    {
        if(!aiEnabled) return;
        machine.CurrentState.Tick();
    }

    // === Các "cửa" public để state (ở file khác) truy cập ===
    // State chỉ QUYẾT ĐỊNH; Enemy THỰC THI.
    public Transform Player => player;
    public Transform PlayerAimPoint => playerAimPoint;
    public EnemyGun Gun => gun;
    public int CurrentHP => currentHP;
    public int MaxHP => maxHP;
    public float StoppingDistance => stoppingDistance;

    public void SetMoveDir(Vector2 d) => moveDir = d;
    public void SetRunAnim(bool v) => animator.SetBool("isRun", v);
    public void PlayDieAnim() => animator.SetTrigger("isDie");

    public void DisableCollider()
    {
        enemyCollider.enabled = false;
    }

    public void StopMoving()
    {
        SetMoveDir(Vector2.zero);
        rb.velocity = Vector2.zero;
    }

    public void SetVelocityDirect(Vector2 v)
    {
        rb.velocity = v;
        overrideVelocity = true;
    }

    public Vector2 GetPathDir(Vector3 target)
    {
        if(aiPath == null) return ((Vector2)(target - transform.position)).normalized;
        Vector2 dir = aiPath.GetMoveDir(target);
        if(dir == Vector2.zero) return ((Vector2)(target - transform.position)).normalized;
        return dir;
    }

    public void ClearVelocityOverride() => overrideVelocity = false;
    
    public void Face(Vector2 dir)
    {
        if (dir.x > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (dir.x < 0)
            transform.localScale = new Vector3(-1, 1, 1);
    }

    void FixedUpdate()
    {
        if (isDead) return;
        if(overrideVelocity) return;
        rb.velocity = moveDir * speed;
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        if(currentHP <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;
 
        machine.ChangeState(DeadState);

        OnDied?.Invoke(this);

    }

    public void DropLoot()
    {
        if (coinPrefab != null && Random.value <= coinDropChance)
        {
            int count = Random.Range(coinMin, coinMax + 1);
            for (int i = 0; i < count; i++)
                SpawnPickup(coinPrefab);
        }

        if (manaGemPrefab != null && Random.value <= manaGemDropChance)
        {
            int count = Random.Range(manaGemMin, manaGemMax + 1);
            for (int i = 0; i < count; i++)
                SpawnPickup(manaGemPrefab);
        }

        if (gunDrops != null && gunPickupPrefab != null)
        {
            foreach (GunDrop drop in gunDrops)
            {
                if (drop == null || drop.gunData == null) continue;
                if (Random.value <= drop.dropChance)
                {
                    Vector2 offset = Random.insideUnitCircle * dropSpread;
                    GameObject obj = Instantiate(gunPickupPrefab, (Vector2)transform.position + offset, Quaternion.identity);
                    GunPickup pickup = obj.GetComponent<GunPickup>();
                    if (pickup != null) pickup.SetData(drop.gunData);
                    break;
                }
            }
        }
    }

    private void SpawnPickup(GameObject prefab)
    {
        Vector2 offset = Random.insideUnitCircle * dropSpread;
        Instantiate(prefab, (Vector2)transform.position + offset, Quaternion.identity);
    }
}
