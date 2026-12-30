using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using UnityEngine;

[CreateAssetMenu(fileName = "EntityStats", menuName = "Entities/EntityStats")]
public class EntityStats : ScriptableObject
{
    //universal class for both players and enemies [since they are more or less the same, if theres difference then parent this]
    [Header("UI stuff")]
    public string Name;
    public Sprite Icon;
    public Side side;

    [Header("Descriptions")]
    public string Description;
    public Sprite RaderChart;

    [Header("Model Reference")]
    public GameObject EntityModel;

    [Header("Stats")]
    //general
    public int MaxHealth;
    public int MaxMana;
    public int BasePDamage;
    public int BaseMDamage;
    public int BaseDefense;

    //movement
    public int Speed;
    public int MaxActionPoints;

    //regen
    [Range(0f, 1f)] public float ManaRegenAmt = 0.1f;


    //prob can add a list here for passive skills / abilities [attacks] <- use scriptable obj for it?
    public List<AttackData> Attacks = new List<AttackData>();
}

public enum Side
{
    Player,
    Enemy
}
