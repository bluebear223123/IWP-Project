using UnityEngine;

[CreateAssetMenu(fileName = "AOEAttackData", menuName = "Attacks/AOEAttack")]
public class AOEAttackData : AttackData
{
    [Header("AOE settings")]
    public AOETargetting AreaTargetting;

    public bool SelfDamaging = false;
    public int AOERange;
}

public enum AOETargetting
{
    Normal,
    Box
}
