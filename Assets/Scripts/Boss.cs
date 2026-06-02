using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss : Enemy
{
    [Header("Boss")]
    [SerializeField] private float phase2HpRatio = 0.5f;
    public bool IsPhase2 => CurrentHP <= MaxHP * phase2HpRatio;

    public float SkillStartTime;
    public const float ChaseDuration = 4f;
    
    //Cac state rieng cua boss
    public BossSpreadShotState SpreadShotState
    {
        get; private set;
    }
    public BossDashState DashState
    {
        get; private set;
    }
    public BossDecideState DecideState
    {
        get; private set;
    }

    private int patternIndex = 0;
    private EnemyState[] phase1Pattern;
    private EnemyState[] phase2Pattern;

    protected override void Start()
    {
        base.Start();
        //Debug.Log("[Boss] Start() chay - day la BOSS!"); 

        SpreadShotState = new BossSpreadShotState(this, machine);
        DashState = new BossDashState(this, machine);
        DecideState = new BossDecideState(this, machine);

        phase1Pattern = new EnemyState[] {ChaseState, SpreadShotState};
        phase2Pattern = new EnemyState[] {ChaseState, SpreadShotState, DashState, SpreadShotState};

        machine.ChangeState(DecideState);
    }

    void OnEnable()
    {
        OnDied += HandleBossDied;
    }

    void OnDisable()
    {
        OnDied -= HandleBossDied;       
    }

    private void HandleBossDied(Enemy e)
    {
        AudioManager.Instance?.PlayBgm(AudioManager.Instance.dungeonMusic);

        if(GameManager.Instance != null)
            GameManager.Instance.Invoke(nameof(GameManager.OnBossDied), 5f);
    }
    public  EnemyState NextPatternState()
    {
        var pattern = IsPhase2 ? phase2Pattern : phase1Pattern;
        EnemyState next = pattern[patternIndex % pattern.Length];
        patternIndex++;
        return next;
    }
}
