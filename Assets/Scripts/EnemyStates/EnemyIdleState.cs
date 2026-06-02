using UnityEngine;

// IDLE: chưa có player. Đứng yên, chờ tới khi tìm thấy player thì sang Chase.
public class EnemyIdleState : EnemyState
{
    public EnemyIdleState(Enemy e, EnemyStateMachine m) : base(e, m) { }

    public override void Enter()
    {
        enemy.SetMoveDir(Vector2.zero);
        enemy.SetRunAnim(false);
    }

    public override void Tick()
    {
        // --- TRANSITION: có player -> đuổi theo ---
        if (enemy.Player != null)
            machine.ChangeState(enemy.ChaseState);
    }
}
