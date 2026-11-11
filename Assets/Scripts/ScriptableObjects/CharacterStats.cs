using UnityEngine;

[CreateAssetMenu(fileName = "CharacterStats", menuName = "Entities/CharacterStats")]
public class CharacterStats : ScriptableObject
{
    public string CharacterName;

    //base stats for the character
    [Header("Character Stats")]
    public int maxHealth;
    public int speed;
    public int maxActionPoints;
}
