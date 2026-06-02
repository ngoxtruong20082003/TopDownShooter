using UnityEngine;

public class EnemyDeadState : EnemyState
{
    public EnemyDeadState(Enemy e, EnemyStateMachine m) : base(e, m) { }

    public override void Enter()
    {
        enemy.StopMoving();
        enemy.PlayDieAnim();
        enemy.DisableCollider();
        enemy.DropLoot();
        Object.Destroy(enemy.gameObject, 3f);
    }

    public override void Tick() { }
}
