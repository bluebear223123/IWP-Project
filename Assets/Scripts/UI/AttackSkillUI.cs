using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AttackSkillUI : MonoBehaviour
{
    //helper class to get update the skill UI
    [Header("UI Reference")]
    //for all the stats
    [SerializeField] private TMP_Text ManaCost;
    [SerializeField] private TMP_Text Name;
    [SerializeField] private TMP_Text ActionPointCost;

    [SerializeField] private Image Targetting;
    [SerializeField] private Image Icon;

    [SerializeField] private TMP_Text Damage;
    [SerializeField] private TMP_Text Description;

    //for storing the reference to the Attack SO
    private AttackData AttackData;

    //helper function to set up the UI
    public void SetUpAttackSkill(AttackData attack)
    {
        ManaCost.text = attack.ManaCost.ToString();
        Name.text = attack.name;
        ActionPointCost.text = attack.ActionPointCost.ToString();
        
        Icon.sprite = attack.Icon;
        Targetting.sprite = attack.Targetting;

        string Dmgtxt = "";
        int dmg = Mathf.Abs(attack.BaseDamage);

        if (attack.DamageType == DamageType.Physcial)
            Dmgtxt = $"Damage: <color=red><size=30>{dmg}</size></color>";
        else if (attack.DamageType == DamageType.Magic)
            Dmgtxt = $"Damage: <color=blue><size=30>{dmg}</size></color>";
        else if (attack.DamageType == DamageType.Support)
            Dmgtxt = $"Damage: <color=green><size=30>{dmg}</size></color>";

            Damage.text = Dmgtxt;

        Description.text = attack.Description;

        //save the attack data to the skill
        AttackData = attack;
    }

    public AttackData GetAttackData() { return AttackData; }
}
