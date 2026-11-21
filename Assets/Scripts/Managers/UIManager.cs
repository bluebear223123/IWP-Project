using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance; //the instance

    //might need to change this later for when theres multiple players to get the active controller
    public CharacterController playerController;

    //fields for getting references to the UI
    [Header("Turn UI")]
    [SerializeField] private TMP_Text roundCounter;
    [SerializeField] private RectTransform TurnOrderPanel;

    [SerializeField] private GameObject TurnPrefab; //for spawning the turn order

    //for keeping track of how many are there spawned
    private List<TurnOrderUI> turnOrderUI = new List<TurnOrderUI>();
    private const int MAX_TURN_DISPLAY = 6;

    [Header("Player Info")]
    //health stuff
    [SerializeField] private RectTransform CharacterStatPanel;

    [SerializeField] private GameObject CharacterStatPrefab;

    //for keeping track of the Health objects that are spawn
    

    //for tracking if the player is moving or attacking
    private bool move = false;
    private bool attack = false;

    void Awake()
    {
        //get the instance
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    //functions for updating UI
    #region UI Update Functions
    public void UpdateRoundCounter(int round)
    {
        roundCounter.text = "Round: " + round.ToString();
    }

    public void UpdateTurnOrder(List<Entity> turnOrder)
    {
        // Clear previous turn order UI
        foreach (TurnOrderUI item in turnOrderUI)
        {
            Destroy(item.gameObject);
        }

        turnOrderUI.Clear();

        // Check if there are any entities
        if (turnOrder.Count == 0)
            return;

        // Always create 6 slots
        for (int i = 0; i < MAX_TURN_DISPLAY; i++)
        {
            // Cycle through the turn order
            Entity character = turnOrder[i % turnOrder.Count];

            // Spawn prefab
            GameObject newTurn = Instantiate(
                TurnPrefab,
                TurnOrderPanel
            );

            // Get the prefab script
            TurnOrderUI turnUI = newTurn.GetComponent<TurnOrderUI>();

            // Get character information
            turnUI.SetUp(
                character.GetIcon(),
                character.GetName(),
                character.GetIsEnemy()
            );

            turnOrderUI.Add(turnUI);
        }
    }
    #endregion

    //functions for the buttons in the UI
    #region Button Functions
    public void MoveBtn()
    {
        playerController.EnableMovement();
        move = true;
        attack = false;
    }

    public void ConfirmBtn()
    {
        if (move)
        {
            playerController.ConfirmMovement();
        }
        else if (attack)
        {
            playerController.AttackConfirm();
        }
    }

    public void AttackBtn()
    {
        playerController.Attack();
        attack = true;
        move = false;
    }

    public void EndTurn()
    {
        playerController.EndTurn();
    }

    public void CancelBtn()
    {
        playerController.CancelAction();
        move = false;
        attack = false;
    }
    #endregion
}
