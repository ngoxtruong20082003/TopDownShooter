using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossDecideState : EnemyState
{
    private Boss boss;
    public BossDecideState(Boss b, EnemyStateMachine m) : base(b, m) {boss = b;}

    public override void Enter()
    {
        enemy.StopMoving();
        boss.SkillStartTime = Time.time;

        EnemyState next = boss.NextPatternState();
        string phaseTag = boss.IsPhase2 ? "PHASE2" : "PHASE1";
        Debug.Log($"[Boss/{phaseTag}] Pattern -> {next.GetType().Name}");

        machine.ChangeState(next);
    }
}
