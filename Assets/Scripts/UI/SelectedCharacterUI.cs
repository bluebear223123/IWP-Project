using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectedCharacterUI : MonoBehaviour
{
    [Header("UI references")]
    [SerializeField] private Image Icon;
    [SerializeField] private TMP_Text Class;

    private EntityStats Player;
    public void SetUpUI(EntityStats Character)
    {
        Icon.sprite = Character.Icon;
        Class.text = Character.name;

        Player = Character;
    }

    public EntityStats Getplayer() { return Player; }
}
