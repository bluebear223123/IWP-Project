using System.Collections.Generic;
using UnityEngine;

public class EnemyAIManager : MonoBehaviour
{
    //manager for storing the data to help with AI for the enemies
    public static EnemyAIManager Instance; //instance for reference

    [Header("Settings")]
    [SerializeField] private int MinPriotiyToTarget;


    //references to all the players and enemies seperatly
    private Dictionary<CharacterController, PlayerStatInfo> PlayerData = new Dictionary<CharacterController, PlayerStatInfo>();
    private List<Enemy> EnemyData = new List<Enemy>();


    //for the priority list of the enemy and player
    private List<PlayerPriority> PriorityList = new List<PlayerPriority>();

    //bools for helping with stuff
    private bool InMatch = false; //for the update loop to not break
    private bool ShouldTarget = false; //for condition to set target for an enemy



    void Awake()
    {
        ///setting up the instance
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    //set up the manager for starting the round
    public void SetUPRoundStart(List<Entity> ActiveEntities)
    {
        //break if it is already in match so it doesnt re configure mid way
        if (InMatch)
            return;

        //reset the storage first
        PlayerData.Clear();
        EnemyData.Clear();
        InMatch = false;

        //fill the list with the data
        foreach (Entity entity in ActiveEntities)
        {
            if (entity == null) continue; //ignore null entities

            //check which one is the entity [player/enemy]
            if (entity is CharacterController player)
            {
                //check if it contains it or not
                if (!PlayerData.ContainsKey(player))
                {
                    //does not contain it so add new player with empty player stat
                    PlayerData.Add(player, new PlayerStatInfo());
                }
            }
            else if (entity is Enemy enemy)
            {
                //check if it contains it or not
                if (!EnemyData.Contains(enemy))
                {
                    //does not contain it so add new enemy in
                    EnemyData.Add(enemy);
                }
            }
        }

        InMatch = true;
    }

    //for increasing the player's data
    public void PlayerSkillUsed(CharacterController player, AttackData attack)
    {
        //bools for checking
        bool IsAttack = false;
        bool IsMelee = false;

        //get the dictionary reference
        PlayerStatInfo info = PlayerData[player];

        if (info == null)
            return;

        if (attack is MeleeAttackData)
        {
            IsAttack = true;
            IsMelee = true;
        }
        else if (attack is RangedAttackData)
        {
            IsAttack = true;
            IsMelee = false;
        }

        if (IsAttack)
        {
            if (IsMelee)
            {
                if (attack.DamageType == DamageType.Physcial)
                    info.PhysicalMeleeUsed++;
                else if (attack.DamageType == DamageType.Magic)
                    info.MagicMeleeUsed++;
            }
            else
            {
                if (attack.DamageType == DamageType.Physcial)
                    info.PhysicalRangedUsed++;
                else if (attack.DamageType == DamageType.Magic)
                    info.MagicRangedUsed++;
            }
        }

        //insert the info back
        PlayerData[player] = info;

        //update the list at the end
        UpdatePriority();
    }

    //function to update the priotity order of targets for the enemies
    public void UpdatePriority()
    {
        // Clear the list
        PriorityList.Clear();

        // Realoocate the list
        foreach (var playerData in PlayerData)
        {
            CharacterController player = playerData.Key;
            PlayerStatInfo info = playerData.Value;

            if (player == null)
                continue;

            float score = 0;

            //Score evaluation
            score += info.PhysicalMeleeUsed * 2;
            score += info.MagicMeleeUsed * 2;
            score += info.PhysicalRangedUsed * 6;
            score += info.MagicRangedUsed * 6;
            score += info.HealingUsed * 10;
            score += info.SupportUsed * 8;

            PriorityList.Add(new PlayerPriority(player, score));
        }

        // Sort from highest to lowest priority
        PriorityList.Sort(
            (a, b) => b.PriorityScore.CompareTo(a.PriorityScore)
        );
    }

    //function to remove certain players in the list
    public void RemovePlayer(CharacterController player)
    {
        if (player == null) return;

        PlayerData.Remove(player);
    }

    //for triggering certain conditions
    private void Update()
    {
        //dont do logics if not in match
        if (!InMatch)
            return;

        if (PriorityList.Count == 0) return;

        //if the first slot is not null
        if (PriorityList[0] != null)
        {
            //for setting the targetting of enemies
            if (PriorityList[0].PriorityScore > MinPriotiyToTarget)
            {
                ShouldTarget = true; //get enemeies that can target players to target a player
            }
            else
            {
                ShouldTarget = false; //get enemiees to stop targetting since the top target has been killed and the next target is not that high
            }
        }
    }

    //helper functions to get info
    #region helper functions (getters)

    //helper function to return the highest prioirty target
    public CharacterController GetHighestTarget()
    {
        //update the priority in case it has changed
        UpdatePriority();

        //retrun the top value
        return PriorityList[0].Player;
    }
    
    //helper function to get the list of all the players 
    public List<CharacterController> GetPlayerList()
    {
        List<CharacterController> playerlist = new List<CharacterController>();

        foreach (var playerData in PlayerData)
        {
            playerlist.Add(playerData.Key);
        }

        return playerlist;
    }
    
    //helper function to get the targetting for the condition
    public bool GetShouldTarget() { return ShouldTarget; }
    #endregion
}
//class for storing type of attacks that player has used to get risk
public class PlayerStatInfo 
{
    public int PhysicalMeleeUsed = 0;
    public int MagicMeleeUsed = 0;
    public int PhysicalRangedUsed = 0;
    public int MagicRangedUsed = 0;
    public int HealingUsed = 0;
    public int SupportUsed = 0;
}

//class for storing the priority of the player
public class PlayerPriority
{
    public CharacterController Player;
    public float PriorityScore;

    public PlayerPriority(CharacterController player, float score)
    {
        Player = player;
        PriorityScore = score;
    }
}