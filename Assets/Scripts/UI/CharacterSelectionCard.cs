using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharacterSelectionCard : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text Name;
    [SerializeField] private Image Icon;

    [SerializeField] private TMP_Text Description;
    [SerializeField] private Image RadarChart;

    [SerializeField] private GameObject SelectedOverlay;

    private EntityStats Character;

    public void SetUpCharacter (EntityStats CharacterData)
    {
        Character = CharacterData;

        Name.text = CharacterData.Name;
        Icon.sprite = CharacterData.Icon;

        Description.text = CharacterData.Description;
        RadarChart.sprite = CharacterData.RaderChart;
    }

    public EntityStats RetrieveCharacterData() { return Character; }
}
