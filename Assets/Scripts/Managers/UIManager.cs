using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance; //the instance

    //might need to change this later for when theres multiple players to get the active controller
    public CharacterController playerController;  

    //fields for getting references to the UI
    [SerializeField] private TMP_Text roundCounter;

    //for tracking if the player is moving or attacking
    private bool move = false;
    private bool attack = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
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
        GameManager.Instance.EndTurn();
    }

    public void CancelBtn()
    {
        playerController.CancelAction();
        move = false;
        attack = false;
    }
    #endregion
}
