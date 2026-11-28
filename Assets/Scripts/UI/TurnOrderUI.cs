using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TurnOrderUI : MonoBehaviour
{
    //handles setting up of the turn order UI
    [Header("UI references")]
    [SerializeField] private Image Icon;
    [SerializeField] private TMP_Text Name;
    [SerializeField] private Image Background;

    //helper function to set the icon and name
    public void SetUp(Sprite icon, string name, bool isenemy)
    {
        Name.text = name;
        Icon.sprite = icon;

        if (isenemy)
            Background.color = Color.red;
        else
            Background.color = Color.blue;
    }
}
