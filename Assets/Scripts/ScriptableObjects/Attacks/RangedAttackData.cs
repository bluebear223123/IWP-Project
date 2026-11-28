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
    public int MaxRange = 5;

    //aoe 
    public Vector2Int AOEarea = new Vector2Int(1, 1);
}

public enum RangedType 
{
    Projectile,
    Lobbed
}