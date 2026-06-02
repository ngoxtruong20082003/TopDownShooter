using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameProgress : MonoBehaviour
{
   public static GameProgress Instance {get; private set;}
   public int currentFloor = 1;
   public int saveCoins = 0;

   public GunData[] savedLoadout;
   public int savedGunIndex;

    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void NextFloor()
    {
        currentFloor++;
        Debug.Log($"[Progress] Floor {currentFloor}");
    }

    public void Reset()
    {
        currentFloor = 1;
        saveCoins = 0;
        savedLoadout = null;
        savedGunIndex = 0;
    }

    public float DifficultyMultiplier => 1f + (currentFloor -1) * 0.3f;

    public int ScaleHp(int baseHp) => Mathf.RoundToInt(baseHp * DifficultyMultiplier);

    public int ScaleDmg(int baseDmg) => Mathf.Max(1, Mathf.RoundToInt(baseDmg * (1f + (currentFloor - 1) * 0.15f)));
}
