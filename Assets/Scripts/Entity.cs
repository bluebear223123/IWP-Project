using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Entity : MonoBehaviour
{
    //Parent class of all entities in the game [both player and enemies]

    //for the indicator
    [SerializeField] protected GameObject indicator;
    [SerializeField] private GameObject Body;
    //for the stats
    [SerializeField] private EntityStats stats;

    //general data
    protected string Name;
    protected Sprite Icon;
    protected bool IsEnemy;

    //stats
    protected int MaxHealth;
    protected int MaxMana;
    protected int Speed;
    protected int MaxActionPoints;

    protected int Health;
    protected int Mana;
    protected int ActionPoints;

    //regen
    protected float ManaRegenAmt;

    //bools
    private bool hasActed = false;
    protected bool isDead = false;

    //for attacks
    protected AttackHandler AttackHandler; //for accessing the manager class

    protected List<AttackRuntimeData> Attacks; //storing the attacks from the defualt

    //for their position on their grid
    protected GridTile currentTile;

    //for taking damage [as of now highlight red]
    private Coroutine damageFlashCoroutine;
    private Color defualt;

    //for taking their turn 
    public abstract IEnumerator TakeTurn();

    //for taking damage and death
    public abstract void TakeDamage(int damage);

    public abstract void Die();


    //for enabling and disabling the indicator
    public void ToggleIndicator(bool toggle) { indicator.SetActive(toggle); }

    //for intialising the stats on awake [to be called by only children]
    protected void InitaiseData()
    {
        Name = stats.Name;
        Icon = stats.Icon;
        IsEnemy = stats.side == Side.Enemy;

        MaxHealth = stats.MaxHealth;
        MaxMana = stats.MaxMana;

        Speed = stats.Speed;
        MaxActionPoints = stats.MaxActionPoints;

        Health = MaxHealth;
        Mana = MaxMana;

        ManaRegenAmt = stats.ManaRegenAmt;

        Attacks = new List<AttackRuntimeData>();

        foreach (AttackData attack in stats.Attacks)
        {
            Attacks.Add(new AttackRuntimeData(attack));
        }

        defualt = Body.GetComponent<Renderer>().material.color;

        //create a new attack handler
        if (AttackHandler == null)
            AttackHandler = new AttackHandler();
    }

    //for regeaning mana / health on turn
    protected int RegenStat(int MaxStat, int CurrStat, float RegenPercent)
    {
        //check if the user is already at max of that stat 
        if (CurrStat >= MaxStat) return 0; //dont regen if they are max

        //prevent broken regen percent
        RegenPercent = Mathf.Max(0, RegenPercent);

        int RegenAmt = Mathf.CeilToInt(MaxStat * RegenPercent); //get the amount that the user can regen
        int AmountToMax = MaxStat - CurrStat; //get the amount that is left from the max

        //get which is lesser
        int FinalRegenAmt = Mathf.Min(RegenAmt, AmountToMax);

        //return to add
        return FinalRegenAmt;
    }

    //for changing the color
    protected void Damaged(int dmg)
    {
        if (damageFlashCoroutine != null)
        {
            StopCoroutine(damageFlashCoroutine);
        }

        damageFlashCoroutine = StartCoroutine(DamageFlash(dmg));
    }

    private IEnumerator DamageFlash(int dmg)
    {
        Color color = Color.red;

        //dmg lesser than 0 so heal
        if (dmg < 0)
        {
            color = Color.green;
        }

        Body.GetComponent<Renderer>().material.color = color;

        yield return new WaitForSeconds(0.1f);

        ResetColor();

        damageFlashCoroutine = null;
    }
    protected void ResetColor()
    {
        Body.GetComponent<Renderer>().material.color = defualt;
    }

    protected void SetColor(Color color)
    {
        Body.GetComponent<Renderer>().material.color = color;
    }

    //for turn end reduction of cds
    protected void ReduceAttackCooldowns()
    {
        foreach (AttackRuntimeData attack in Attacks)
        {
            attack.ReduceCooldown();
        }
    }

    //for getting if the attack can be used
    public bool CanUseAttack(AttackRuntimeData attack)
    {
        return attack != null && !attack.IsOnCooldown();
    }

    //for starting the attack cooldown
    protected void StartAttackCooldown(AttackData attack)
    {
        if (attack == null) return;

        foreach (AttackRuntimeData attackData in Attacks)
        {
            if (attackData.attack == attack)
            {
                attackData.StartCooldown();
                break;
            }
        }
    }

    //getters
    public bool GetHasActed() { return hasActed; }
    public int GetSpeed() { return Speed; }
    public int GetMaxHealth() { return MaxHealth; }
    public int GetHealth() { return Health; }
    public int GetMaxMana() { return MaxMana; }
    public int GetMana() { return Mana; }
    public bool GetIsDead() { return isDead; }
    public string GetName() { return Name; }
    public Sprite GetIcon() { return Icon; }
    public bool GetIsEnemy() { return IsEnemy; }
    public List<AttackRuntimeData> GetAttacks() { return Attacks; }
    public GridTile GetCurrentTile() { return currentTile; }
    public EntityStats GetStats() { return stats; }

    //setters
    public void SetHasActed(bool set) { hasActed = set; }
    public void SetCurrentTile(GridTile tile) { currentTile = tile; }
    public void SetHealth(int health) { Health = health; }
    public void SetMana(int mana) {  Mana = mana; }
}

[System.Serializable]
public class AttackRuntimeData
{
    public AttackData attack;
    public int currentCooldown;

    public AttackRuntimeData(AttackData attackData)
    {
        attack = attackData;
        currentCooldown = 0;
    }

    public bool IsOnCooldown()
    {
        return currentCooldown > 0;
    }

    public void StartCooldown()
    {
        currentCooldown = attack.CoolDown;
    }

    public void ReduceCooldown()
    {
        if (currentCooldown > 0)
            currentCooldown--;
    }
}

