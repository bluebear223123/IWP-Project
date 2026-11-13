using System.Collections;
using UnityEngine;

public abstract class Entity : MonoBehaviour
{
    //Parent class of all entities in the game [both player and enemies]

    //general stats
    protected int MaxHealth;
    protected int Speed;
    protected int MaxActionPoints;

    protected int Health;
    protected int ActionPoints;

    //bools
    private bool hasActed = false;
    protected bool isDead = false;

    public abstract IEnumerator TakeTurn();

    //getters
    public bool GetHasActed() { return hasActed; }

    public int GetSpeed() { return Speed; }

    public int GetHealth() { return Health; }

    public bool GetIsDead() { return isDead; }

    //setters
    public void SetHasActed(bool set) { hasActed = set; }
}
