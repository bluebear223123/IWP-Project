using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AttackSkillUI : MonoBehaviour
{
    //helper class to get update the skill UI
    [Header("UI Reference")]
    //for all the stats
    [SerializeField] private TMP_Text Name;

    [SerializeField] private Image Targetting;
    [SerializeField] private TMP_Text Range;

    [SerializeField] private TMP_Text DamageType;
    [SerializeField] private TMP_Text Damage;
    [SerializeField] private TMP_Text ManaCost;
    [SerializeField] private TMP_Text ActionPointCost;
    [SerializeField] private TMP_Text Cooldown;
    [SerializeField] private TMP_Text Pierce;

    //for toggling states
    [SerializeField] private GameObject CooldownPanel;

    //for storing the reference to the Attack SO
    private AttackData AttackData;

    //helper function to set up the UI
    public void SetUpAttackSkill(AttackData attack)
    {
        Name.text = attack.name;
        //Targetting.sprite = targetting;
        Range.text = "3 x 3";

        if (attack.DamageType == global::DamageType.Physcial)
            DamageType.text = "Type: Physical";
        else if (attack.DamageType == global::DamageType.Magic)
            DamageType.text = "Type: Magic";

        Damage.text = "Damage: " + attack.BaseDamage.ToString();
        ManaCost.text = "Mana Cost: " + attack.ManaCost.ToString();
        ActionPointCost.text = "Action Cost: " + attack.ActionPointCost.ToString();
        Cooldown.text = "Cooldown: " + attack.CoolDown.ToString();

        if (attack is MeleeAttackData)
            Pierce.text = "Targets: infinte";
        else if (attack is RangedAttackData rangeattack)
            Pierce.text = "Targets: " + rangeattack.PierceCount.ToString();

        AttackData = attack;

        //to be implemented
        CooldownPanel.SetActive(false);
    }

    public AttackData GetAttackData() { return AttackData; }
}
