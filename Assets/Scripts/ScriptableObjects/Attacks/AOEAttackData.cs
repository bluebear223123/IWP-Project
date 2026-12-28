using UnityEngine;

[CreateAssetMenu(fileName = "AOEAttackData", menuName = "Attacks/AOEAttack")]
public class AOEAttackData : AttackData
{
    [Header("AOE settings")]
    public bool SelfDamaging = false;
    public int AOERange;
}
