using UnityEngine;

[CreateAssetMenu(fileName = "MeleeAttackData", menuName = "Attacks/MeleeAttack")]
public class MeleeAttackData : AttackData
{
    //for melee based attacks
    [Header("Melee settings")]
    public Vector2Int AttackArea = new Vector2Int(1, 1);
}
