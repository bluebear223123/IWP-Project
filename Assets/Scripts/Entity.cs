using System.Collections;
using UnityEngine;

public abstract class Entity : MonoBehaviour
{
    //Parent class of all entities in the game [both player and enemies]

    //for the indicator
    [SerializeField] protected GameObject indicator;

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

    //bools
    private bool hasActed = false;
    protected bool isDead = false;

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

    //setters
    public void SetHasActed(bool set) { hasActed = set; }
}
