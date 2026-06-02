using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBullet : Bullet
{
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);
        if(ownerTeam != Team.Enemy) return;

        PlayerStats player = collision.GetComponent<PlayerStats>();
        if(player != null)
        {
            player.TakeDamage(damage);
            //Debug.Log("-1 HP - player");
            Destroy(gameObject);
        }
    }
}
