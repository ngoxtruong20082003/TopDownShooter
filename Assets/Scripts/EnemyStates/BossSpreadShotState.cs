using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossSpreadShotState : EnemyState
{
    private Boss boss;
    private float timer;
    private const float duration = 1.5f;

    public BossSpreadShotState(Boss b, EnemyStateMachine m) : base(b, m) {boss = b;}

    public override void Enter()
    {
        Debug.Log("<color=orange>[Boss] >>> SPREAD SHOT</color>");
        Debug.Log("[Boss] SPREAD SHOT FIRED!");
        timer = 0f;
        enemy.SetRunAnim(false);
        enemy.StopMoving();

        Vector2 dir = ((Vector2)enemy.Player.position - (Vector2)enemy.transform.position).normalized;

        Vector2[] dirs = new Vector2[5];
        for(int i = -2; i <= 2; i++)
        {
            float angle = i * 15f;
            dirs[i + 2] = Quaternion.Euler(0, 0, angle) * dir;
        } 
        enemy.Gun.Aim(dir);
        enemy.Gun.ShootFan(dirs);
    }

    public override void Tick()
    {
        timer += Time.deltaTime;
        if(timer >= duration)
            machine.ChangeState(boss.DecideState);
    }

}
