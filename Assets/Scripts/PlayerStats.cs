using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerStats : MonoBehaviour
{

    [Header("Hp")]
    public int maxHP;
    private int currentHP;
    [SerializeField] private UiHpBar uiHpBar;

    [Header("Mana")]
    public int maxMana;
    private int currentMana;
    [SerializeField] private UiManaBar uiManaBar;


    [Header("Coin")]
    [SerializeField] private UiCoin uiCoin;
    private int coins;
    public int Coins => coins;
    


    [Header("Armor Regen")]
    public int maxArmor;
    private int currentArmor;
    [SerializeField] private UiArmorBar uiArmorBar;
    public float armorRegenDelay = 2.5f;
    public float armorRegenRate = 1f;
    private float lastDamageTime;
    private float regenAccumulator;

    [Header("Armor")]
    public int defense;

    private Animator animator;
    private bool isDie = false;
    private bool initialized = false;


    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        RegenArmor();
    }

    public void TakeDamage(int dmg)
    {
        if (!initialized) return;
        if (isDie) return;

        lastDamageTime = Time.time;
        regenAccumulator = 0f;

        int finalDamage = Mathf.Max(dmg - defense, 1);

        if(currentArmor > 0)
        {
            currentArmor -= finalDamage;

            if(currentArmor < 0)
            {
                currentHP += currentArmor;
                currentArmor = 0;
            }
        }
        else
        {
            currentHP -= finalDamage;
        }

        if (uiHpBar != null)
        {
            uiHpBar.UpdateHpBar(currentHP, maxHP);
        }

        if (uiArmorBar != null)
        {
            uiArmorBar.UpdateArmorBar(currentArmor, maxArmor);
        }

        if(currentHP <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        isDie = true;

        if(animator != null)
        {
            animator.SetBool("isDie", true);
        }

        // tat di chuyen va tan cong
        GetComponent<PlayerController>().enabled = false;

        // tat collider
        GetComponent<Collider2D>().enabled = false;

        // tat gun
        GetComponentInChildren<Gun>().enabled = false;

        Invoke(nameof(NotifyGameOver), 1f);

        AudioManager.Instance?.PlaySfx(AudioManager.Instance.playerDie, 1f);
    }


    public void AddMana(int amount)
    {
        currentMana = Mathf.Min(currentMana + amount, maxMana);
        if (uiManaBar != null)
            uiManaBar.UpdateManaBar(currentMana, maxMana);
    }

    public void Heal(int amount)
    {
        currentHP = Mathf.Min(currentHP + amount, maxHP);
        if(uiHpBar != null)
            uiHpBar.UpdateHpBar(currentHP, maxHP);
    }

    public void AddArmor(int amount)
    {
        currentArmor = Mathf.Min(currentArmor + amount, maxArmor);
        if(uiArmorBar != null)
            uiArmorBar.UpdateArmorBar(currentArmor, maxArmor);
    }

    public void AddCoin(int amount)
    {
       coins = Mathf.Max(0, coins + amount);
       if(uiCoin != null)
        uiCoin.UpdateCoin(coins);
    }

    public bool UseMana(int cost)
    {
        if(currentMana < cost)
            return false;

        currentMana -= cost;
        if (uiManaBar != null)
            uiManaBar.UpdateManaBar(currentMana, maxMana);
        return true;
    }



    private void RegenArmor()
    {
        if(isDie) return;
        if(currentArmor >= maxArmor) return;

        if(Time.time - lastDamageTime < armorRegenDelay) return;

        regenAccumulator += Time.deltaTime * armorRegenRate;

        if(regenAccumulator >= 1f)
        {
            int regenAmount = Mathf.FloorToInt(regenAccumulator);
            currentArmor = Mathf.Min(currentArmor + regenAmount, maxArmor);
            regenAccumulator -= regenAmount;

            if (uiArmorBar != null)
                uiArmorBar.UpdateArmorBar(currentArmor, maxArmor);
        }
    }

    public void Initialize(CharacterData character)
    {
        maxHP = character.maxHP;
        maxMana = character.maxMana;
        maxArmor = character.maxArmor;
        defense = character.defense;

        currentHP = maxHP;
        currentMana = maxMana;
        currentArmor = maxArmor;

        if(GameProgress.Instance != null && GameProgress.Instance.saveCoins > 0)
        {
            coins = GameProgress.Instance.saveCoins;
        }

        if(uiHpBar != null)
        {
            uiHpBar.UpdateHpBar(currentHP, maxHP);
        }

        if (uiCoin != null)
        {
            uiCoin.UpdateCoin(coins);
        }

        if (uiManaBar != null)
        {
            uiManaBar.UpdateManaBar(currentMana, maxMana);
        }

        if (uiArmorBar != null)
        {
            uiArmorBar.UpdateArmorBar(currentArmor, maxArmor);
        }

        initialized = true;

    }

    public void NotifyGameOver()
    {
        if(GameManager.Instance != null) 
            GameManager.Instance.OnPlayerDied();
    }
}
