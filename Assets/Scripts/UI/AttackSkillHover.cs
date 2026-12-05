using UnityEngine;
using UnityEngine.EventSystems;

public class AttackSkillHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private AttackSkillUI attack; 
    [SerializeField] private RectTransform cardVisual;

    private Vector2 originalPosition;

    private void Start()
    {
        originalPosition = cardVisual.anchoredPosition;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // Move card upwards
        cardVisual.anchoredPosition = originalPosition + new Vector2(0, 80);

        // Show attack information
        UIManager.Instance.PreviewAttack(attack.GetAttackData());
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        // Return card to original position
        cardVisual.anchoredPosition = originalPosition;

        // Restore selected attack preview
        UIManager.Instance.ClearAttackPreivew();
    }
}
