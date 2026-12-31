using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectedCharacterUI : MonoBehaviour
{
    [Header("UI references")]
    [SerializeField] private Image Icon;
    [SerializeField] private TMP_Text Class;

    public void SetUpUI(EntityStats Character)
    {
        Icon.sprite = Character.Icon;
        Class.text = Character.name;
    }
}
