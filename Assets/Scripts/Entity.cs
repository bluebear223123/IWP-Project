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

    public abstract IEnumerator TurnTaken();
}
