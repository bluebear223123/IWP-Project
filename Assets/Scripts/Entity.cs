using System.Collections;
using UnityEngine;

public abstract class Entity : MonoBehaviour
{
    //Parent class of all entities in the game [both player and enemies]

    //general stats
    private int MaxHealth;
    private int Health;
    private int Speed;

    //bools
    private bool hasActed = false;

    public abstract IEnumerator TakeTurn();

    //getter for has acted
    public bool GetHasActed() { return hasActed; }

    //setter for has acted
    public void SetHasActed(bool set) {  hasActed = set; }

    public int GetSpeed() { return Speed; }
}
