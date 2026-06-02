using UnityEngine;

public class EnemyChaseState : EnemyState
{
    public EnemyChaseState(Enemy e, EnemyStateMachine m) : base( e, m)
    {
        
    }

    public override void Enter()
    {
        enemy.SetRunAnim(true);
        if (enemy is Boss) Debug.Log("<color=cyan>[Boss] >>> CHASE</color>");
    }

    public override void Tick()
    {
        if(enemy.Player == null)
        {
            machine.ChangeState(enemy.IdleState);
            return;
        }  

        Vector2 offset = Random.insideUnitCircle * 0.5f;
        Vector2 targetPos = enemy.PlayerAimPoint.position + (Vector3)offset;

        Vector2 rawDir = targetPos - (Vector2)enemy.transform.position;
        float distance = rawDir.magnitude;
        Vector2 aimDir = rawDir.normalized;
        Vector2 dir = enemy.GetPathDir(enemy.PlayerAimPoint.position);

        enemy.Gun.Aim(aimDir);
        enemy.Gun.Shoot(aimDir);
        enemy.SetMoveDir(dir);
        enemy.Face(aimDir);

        if(distance <= enemy.StoppingDistance)
        {
            machine.ChangeState(enemy.AttackState);
            return;
        }

        if(enemy is Boss b && Time.time - b.SkillStartTime > Boss.ChaseDuration)
        {
            machine.ChangeState(b.DecideState);
            return;
        }
    }
    

    public override void Exit()
    {
        enemy.SetRunAnim(false);
    }
}
