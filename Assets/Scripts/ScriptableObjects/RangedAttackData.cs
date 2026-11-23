using UnityEngine;

[CreateAssetMenu(fileName = "RangedAttackData", menuName = "Attacks/RangedAttack")]
public class RangedAttackData : AttackData
{
    //for ranged attacks
    [Header("Ranged Settings")]
    //projectiles settings
    public RangedType RangedType;
    public int PierceCount;

    //range
    public int MaxRange;

    //aoe 
    public Vector2Int AOEarea;
}

public enum RangedType 
{
    Projectile,
    Lobbed
}