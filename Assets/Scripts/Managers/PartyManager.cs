using System.Collections.Generic;
using UnityEngine;

public class PartyManager : MonoBehaviour
{
    //main manager for party clearing
    public static PartyManager Instance;

    private Dictionary<EntityStats, CharacterCondition> CharacterConditions = new Dictionary<EntityStats, CharacterCondition>();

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
        //create the base data for condition
        CharacterCondition condition = new CharacterCondition();
        condition.CurrentHealth = character.MaxHealth;
        condition.CurrentMana = character.MaxMana;

        //add the relevant character conditions
        CharacterConditions.Add(character, condition);
    }

    public Dictionary<EntityStats, CharacterCondition> GetCharacters() { return CharacterConditions; }

    //for updating the health and mana of each party member in the team
    public void SaveCharacterConditions(EntityStats character, Entity stats)
    {
        if (CharacterConditions.TryGetValue(character, out CharacterCondition condition))
        {
            condition.CurrentHealth = stats.GetHealth();
            condition.CurrentMana= stats.GetMana();
        }
    }

    //for loading the character conditions
    public void LoadCharacterConditions(List<Entity> entities)
    {
        //loop thorugh each entity given
        foreach (Entity entity in entities)
        {
            //check if it is a character controller [player character]
            if (entity is CharacterController)
            {
                //check if it is in the dictionary
                if (CharacterConditions.TryGetValue(entity.GetStats(), out CharacterCondition condition))
                {
                    //set the stuff accordingly
                    entity.SetHealth(condition.CurrentHealth);
                    entity.SetMana(condition.CurrentMana);
                }
            }
        }
    }
}

//class for storing character condition through floors
[System.Serializable]
public class CharacterCondition
{
    public int CurrentHealth;
    public int CurrentMana;
}