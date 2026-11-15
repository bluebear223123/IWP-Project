using System.Collections;
using UnityEngine;

public abstract class Entity : MonoBehaviour
{
    //Parent class of all entities in the game [both player and enemies]

    //for the indicator
    [SerializeField] protected GameObject indicator;

    //general stats
    protected int MaxHealth;
    protected int Speed;
    protected int MaxActionPoints;

    protected int Health;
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


    //getters
    public bool GetHasActed() { return hasActed; }

    public int GetSpeed() { return Speed; }

    public int GetHealth() { return Health; }

    public bool GetIsDead() { return isDead; }

    //setters
    public void SetHasActed(bool set) { hasActed = set; }
}
