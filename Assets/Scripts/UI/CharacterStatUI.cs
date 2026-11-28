using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharacterStatUI : MonoBehaviour
{
    //for storing all the stuff for ease of editing the UI
    [Header("UI References")]
    [SerializeField] private TMP_Text Name;
    [SerializeField] private Image Icon;
    
    [SerializeField] private Image HealthBar;
    [SerializeField] private TMP_Text HealthAmt;
    [SerializeField] private Image ManaBar;
    [SerializeField] private TMP_Text ManaAmt;

    [SerializeField] private GameObject DeadPanel;

    public void SetUp(string name, Sprite icon, int MaxHealth, int MaxMana)
    {
        //set up the basic things first
        Name.text = name;
        Icon.sprite = icon;

        //update the stats
        UpdateHealth(MaxHealth, MaxHealth);
        UpdateMana(MaxMana, MaxMana);

        ToggleDeadUI(false);
    }

    //update health only
    public void UpdateHealth(int MaxHealth, int CurHealth)
    {
        //set the text
        HealthAmt.text = CurHealth + " / " + MaxHealth;

        //updadte the bar
        HealthBar.fillAmount = (float)CurHealth / MaxHealth;
    }

    //update mana only
    public void UpdateMana(int MaxMana, int CurMana)
    {
        //set the text
        ManaAmt.text = CurMana + " / " + MaxMana;

        //updadte the bar
        ManaBar.fillAmount = (float)CurMana / MaxMana;
    }

    public void ToggleDeadUI(bool dead) { DeadPanel.SetActive(dead); }
}
