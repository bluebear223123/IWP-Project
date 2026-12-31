using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    //main UI manager of the game
    public static UIManager Instance; //the instance

    [Header("All UIs")]
    [SerializeField] private GameObject CharacterSelectionUI;
    [SerializeField] private GameObject GamePlayUI;

    [Header("Character Selection UI")]
    //for getting all the different characters in the game
    [SerializeField] private List<EntityStats> Characters = new List<EntityStats>();

    //for showing the different characters 
    [SerializeField] private GameObject CharacterDisplayPrefab;
    [SerializeField] private RectTransform CharacterDisplayPanel;

    [SerializeField] private GameObject InsufficientCharactersPopup;

    [Header("Selected Characters UI")]
    //for showing the selected characters
    [SerializeField] private GameObject SelectedCharacterPrefab;
    [SerializeField] private RectTransform SelectedCharacterPanel;

    private Dictionary<EntityStats,SelectedCharacterUI> SelectedCharacters = new Dictionary<EntityStats, SelectedCharacterUI>();

    //for gameplayer
    //for getting the active player
    [Header("GamePlay UI")]
    public CharacterController playerController;

    //buttons for choices [to turn off and on]
    [Header("Panels for selection")]
    [SerializeField] private GameObject ChoicePanel;
    [SerializeField] private GameObject ConfirmPanel;
    [SerializeField] private GameObject AttackSelectPanel;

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
    private Dictionary<Entity, CharacterStatUI> characterStatUI = new Dictionary<Entity, CharacterStatUI>();

    [Header("Attack Skills")]
    [SerializeField] private RectTransform AttackSkillPanel;
    [SerializeField] private RectTransform AttackSkillPreview;
    [SerializeField] private GameObject AttackSkillPrefab;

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

        //set the action panel to true and the options to false
        ChoicePanel.SetActive(true);
        ConfirmPanel.SetActive(false);
        AttackSelectPanel.SetActive(false);
    }

    //toggling different UI
    public void ToggleInGameUI(bool toggle)
    {
        //toggle it to active or not
        GamePlayUI.SetActive(toggle);

        //if toggle is true then set up the things and disable all the other uncessary ones
        if (toggle)
        {

            //disable the unessary UI
            ToggleCharacterSelectionUI(false);
        }
    }

    public void ToggleCharacterSelectionUI(bool toggle)
    {
        //toggle it to active or not
        CharacterSelectionUI.SetActive(toggle);

        //if toggle is true then set up the things and disable all the other uncessary ones
        if (toggle)
        {
            //clear all the children inside the gameobject
            foreach (Transform child in CharacterDisplayPanel)
            {
                Destroy(child);
            }

            //loop through all the saved characters
            foreach (EntityStats CharacterData in Characters)
            {
                GameObject CharacterCard = Instantiate(CharacterDisplayPrefab, CharacterDisplayPanel);

                CharacterSelectionCard Card = CharacterCard.GetComponent<CharacterSelectionCard>();

                Card.SetUpCharacter(CharacterData);
            }


            //disable the unessary UI
            ToggleInGameUI(false);
        }
    }

    //for selection and deselection of characters
    public void CharacterSelection(EntityStats character)
    {
        //try to get the value if the value can be obtained then remove
        if (SelectedCharacters.TryGetValue(character, out SelectedCharacterUI selectedCharacter))
        {
            //remove the character
            Destroy(selectedCharacter.gameObject);
            
            //remove the dictionary key and value
            SelectedCharacters.Remove(character);
        }
        else
        {
            //add the character
            GameObject CharacterUI = Instantiate(SelectedCharacterPrefab, SelectedCharacterPanel);

            SelectedCharacterUI UI = CharacterUI.GetComponent<SelectedCharacterUI>();

            UI.SetUpUI(character);

            SelectedCharacters.Add(character, UI);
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

    public void SetupPlayerHealth(List<Entity> EntityList)
    {
        // Clear existing UI elements
        foreach (var ui in characterStatUI.Values)
        {
            Destroy(ui.gameObject);
        }

        characterStatUI.Clear();

        foreach (Entity entity in EntityList)
        {
            // Only create UI for players
            if (entity == null || entity.GetIsEnemy())
                continue;

            // Prevent duplicates
            if (characterStatUI.ContainsKey(entity))
                continue;

            // Spawn prefab
            GameObject newPlayer = Instantiate(
                CharacterStatPrefab,
                CharacterStatPanel
            );

            // Get the prefab script
            CharacterStatUI playerUI =
                newPlayer.GetComponent<CharacterStatUI>();

            // Set up character information
            playerUI.SetUp(
                entity.GetName(),
                entity.GetIcon(),
                entity.GetMaxHealth(),
                entity.GetMaxMana()
            );

            // Store the Entity and its corresponding UI
            characterStatUI.Add(entity, playerUI);
        }
    }

    public void UpdateCharacterHealth(Entity entity)
    {
        // Check if this entity has a UI
        if (characterStatUI.TryGetValue(entity, out CharacterStatUI ui))
        {
            ui.UpdateHealth(
                entity.GetMaxHealth(),
                entity.GetHealth()
            );
        }
    }

    public void UpdateCharacterMana(Entity entity)
    {
        // Check if this entity has a UI
        if (characterStatUI.TryGetValue(entity, out CharacterStatUI ui))
        {
            ui.UpdateMana(
                entity.GetMaxMana(),
                entity.GetMana()
            );
        }
    }

    public void UpdateCharacterStatus(Entity entity)
    {
        // Check if this entity has a UI
        if (characterStatUI.TryGetValue(entity, out CharacterStatUI ui))
        {
            ui.ToggleDeadUI(entity.GetIsDead());
        }
    }
    #endregion

    //functions for the buttons in the UI
    #region Button Functions
    public void ConfirmCharacterSelection()
    {
        //check if the player has selected enough characters to start
        if (SelectedCharacters.Count < 4)
        {
            //insufficient characters so failure popup
            InsufficientCharactersPopup.SetActive(true);
            return;
        }

        //has selected 4 characters so get ready to start the game
        foreach (var character in SelectedCharacters)
        {
            PartyManager.Instance.AddSelectedCharacter(character.Key);
        }
    }

    //for closing popups
    public void ClosePopups(GameObject popup)
    {
        popup.SetActive(false);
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
    }

    public void CancelBtn()
    {
        playerController.CancelAction();
        move = false;
        attack = false;

        ClearAttackPreivew();
    }

    public void AttackSelectedBtn(AttackSkillUI attackUI)
    {
        if (attackUI != null)
            playerController.SelectAttack(attackUI.GetAttackData());
    }
    #endregion

    //helper functions to toggle action or confirmation
    public void ToggleConfirmation()
    {
        //set the panels to false and true
        ChoicePanel.SetActive(false);
        ConfirmPanel.SetActive(true);
        AttackSelectPanel.SetActive(false);
    }

    public void ToggleAction()
    {
        //set the panels to false and true
        ChoicePanel.SetActive(true);
        ConfirmPanel.SetActive(false);
        AttackSelectPanel.SetActive(false);
    }

    public void ToggleAttackSelection(List<AttackData> data)
    {
        // toggle the attack selection screen
        //turn off the other panels and turn this one on
        ChoicePanel.SetActive(false);
        ConfirmPanel.SetActive(false);
        AttackSelectPanel.SetActive(true);

        //clear the children inside this gameobject
        foreach (Transform child in AttackSkillPanel)
        {
            Destroy(child.gameObject);
        }

        AttackSkillLayout layout = AttackSkillPanel.GetComponent<AttackSkillLayout>();

        //initalise the nodes for the attack selection
        foreach (AttackData dataItem in data)
        {
            GameObject attack = Instantiate(AttackSkillPrefab, AttackSkillPanel);

            AttackSkillUI attackSkill = attack.GetComponent<AttackSkillUI>();
            Button attackButton = attack.GetComponent<Button>();

            attackSkill.SetUpAttackSkill(dataItem);
            attackButton.onClick.AddListener(() => AttackSelectedBtn(attackSkill));
        }

        if (layout != null) layout.UpdateCardSpacing();
    }
    
    public void PreviewAttack(AttackData attack)
    {
        ClearAttackPreivew();

        //create a new card into it
        GameObject attk = Instantiate(AttackSkillPrefab, AttackSkillPreview);

        AttackSkillUI attackSkill = attk.GetComponent<AttackSkillUI>();

        attackSkill.SetUpAttackSkill(attack);
    }

    public void ClearAttackPreivew() 
    {
        //clear the children inside the preview
        foreach (Transform child in AttackSkillPreview)
        {
            Destroy(child.gameObject);
        }
    }
}
