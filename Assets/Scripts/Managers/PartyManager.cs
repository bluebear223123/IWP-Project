using System.Collections.Generic;
using UnityEngine;

public class PartyManager : MonoBehaviour
{
    //main manager for party clearing
    public static PartyManager Instance;

    private List<EntityStats> Characters = new List<EntityStats>();

    public void Awake()
    {
        //create the instance
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddSelectedCharacter(EntityStats character)
    {
        //check if it contains the character already
        if (Characters.Contains(character)) return;

        //if not then add
        Characters.Add(character);
    }

    public List<EntityStats> GetCharacters() { return Characters; }
}
