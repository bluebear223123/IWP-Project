using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public CharacterController playerController;  

    public TMP_Text turnCounter;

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
    }
}
