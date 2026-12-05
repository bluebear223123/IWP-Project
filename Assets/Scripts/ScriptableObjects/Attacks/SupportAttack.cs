using UnityEngine;

[CreateAssetMenu(fileName = "SupportAttack", menuName = "Attacks/SupportAttack")]
public class SupportAttack : AttackData
{
    //for support attacks
    [Header("Support Settings")]
    //projectiles settings
    public SupportType SupportType;
  
    //range
    public int MaxRange = 5;

    //aoe 
    public Vector2Int AOEarea = new Vector2Int(1, 1);
}

public enum SupportType
{
    Targetted,
    Area
}