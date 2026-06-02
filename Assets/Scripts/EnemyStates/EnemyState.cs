using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EnemyState
{
    protected Enemy enemy;
    protected EnemyStateMachine machine;
    public EnemyState(Enemy enemy, EnemyStateMachine machine)
    {
        this.enemy = enemy;
        this.machine = machine;
    }

    public virtual void Enter() {}
    public virtual void Tick() {}
    public virtual void Exit() {}
}