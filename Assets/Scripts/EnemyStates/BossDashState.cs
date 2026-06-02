using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossDashState : EnemyState
{
    private Boss boss;
    private Vector2 dashDir;
    private float timer;
    private const float dashTime = 0.4f;
    private const float dashSpeed = 12f;

    public BossDashState(Boss b, EnemyStateMachine m) : base(b, m) {boss = b;}

    public override void Enter()
    {
        Debug.Log("<color=red>[Boss] >>> DASH</color>");
        timer = 0f;
        dashDir = ((Vector2)enemy.Player.position - (Vector2)enemy.transform.position).normalized;
        enemy.Face(dashDir);
    }

    public override void Tick()
    {
        enemy.SetMoveDir(dashDir * dashSpeed);
        timer += Time.deltaTime;
        if(timer >= dashTime)
            machine.ChangeState(boss.DecideState);
    }

    public override void Exit()
    {
        enemy.StopMoving();
    }
}
