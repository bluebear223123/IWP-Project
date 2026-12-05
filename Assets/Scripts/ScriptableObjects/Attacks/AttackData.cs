using UnityEngine;

[CreateAssetMenu(fileName = "AttackData", menuName = "Attacks/AttackData")]
public abstract class AttackData : ScriptableObject
{
    //parent class as the base for all the attacks
    [Header("Attack Info")]
    public string Name;
    public Sprite Targetting;
    public Sprite Icon;
    [TextArea] public string Description;

    [Header("Stats")]
    public DamageType DamageType;
    public int BaseDamage;
    public int CoolDown;

    //cost
    public int ActionPointCost;
    public int ManaCost;
}

public enum DamageType
{
    Physcial,
    Magic,
    Support
}
