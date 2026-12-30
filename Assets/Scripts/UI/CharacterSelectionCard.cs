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
    private bool Selected = false;

    public void SetUpCharacter (EntityStats CharacterData)
    {
        Character = CharacterData;

        Name.text = CharacterData.Name;
        Icon.sprite = CharacterData.Icon;

        Description.text = CharacterData.Description;
        RadarChart.sprite = CharacterData.RaderChart;
    }

    public EntityStats RetrieveCharacterData() { return Character; }

    public void SelectedCharacter(CharacterSelectionCard selectionCard)
    {
        //check if the character is selected here already
        if (Selected)
        {
            //deselect the character
            UIManager.Instance.CharacterSelection(Character);

            Selected = false;
            SelectedOverlay.SetActive(false);
        }
        else
        {
            //select the character
            UIManager.Instance.CharacterSelection(Character);

            Selected = true;
            SelectedOverlay.SetActive(true);
        }
    }
}
