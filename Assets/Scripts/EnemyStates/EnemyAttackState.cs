using UnityEngine;

// ATTACK: đủ gần player -> đứng yên bắn (phần "distance <= stoppingDistance" cũ).
public class EnemyAttackState : EnemyState
{
       public EnemyAttackState(Enemy e, EnemyStateMachine m) : base(e, m) { }

    public override void Enter()
    {
        enemy.SetRunAnim(false); // đứng bắn -> tắt animation chạy

        if (enemy is Boss) Debug.Log("<color=yellow>[Boss] >>> ATTACK</color>");
    }

    public override void Tick()
    {
        // Mất player -> về Idle
        if (enemy.Player == null)
        {
            machine.ChangeState(enemy.IdleState);
            return;
        }

        Vector2 offset = Random.insideUnitCircle * 0.5f;
        Vector2 targetPos = enemy.PlayerAimPoint.position + (Vector3)offset;

        Vector2 rawDir = targetPos - (Vector2)enemy.transform.position;
        float distance = rawDir.magnitude;
        Vector2 dir = rawDir.normalized;

        enemy.Gun.Aim(dir);
        enemy.Gun.Shoot(dir);
        enemy.SetMoveDir(Vector2.zero); // Attack thì ĐỨNG YÊN
        enemy.Face(dir);

       if(enemy is Boss b && Time.time - b.SkillStartTime > Boss.ChaseDuration)
        {
            machine.ChangeState(b.DecideState);
            return;
        }

        // --- TRANSITION: player chạy xa -> đuổi tiếp ---
        if (distance > enemy.StoppingDistance)
            machine.ChangeState(enemy.ChaseState);
    }
}
