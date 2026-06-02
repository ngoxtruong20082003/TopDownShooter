using UnityEngine;

public class Bullet : MonoBehaviour
{
    protected Vector2 direction;
    public float speed = 10f;
    protected int damage;
    protected Team ownerTeam;
    [SerializeField] protected float lifeTime = 3f;
    
    protected virtual void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    public void SetDirection(Vector2 dir)
    {
        direction = dir.normalized;

        // xoay vien dan theo huong bay
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
    }

    public void SetOwner(Team team) => ownerTeam = team;

    public void SetDamage(int dmg, float critChance, float critMultiplier)
    {
        if(Random.value < critChance)
        {
            damage = Mathf.RoundToInt(dmg * critMultiplier);
            //Debug.Log("Critical Hit! Damage: " + damage);
        }
        else
        {
            damage = dmg;
        }
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Wall"))
        {
            Destroy(gameObject);
            return;
        }
    }
}