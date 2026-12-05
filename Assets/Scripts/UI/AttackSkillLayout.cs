
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class AttackSkillLayout : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private HorizontalLayoutGroup layoutGroup;
    [SerializeField] private RectTransform cardContainer;

    [Header("Card Settings")]
    [SerializeField] private float cardWidth = 280f;

    [Header("Spacing Limits")]
    [SerializeField] private float minSpacing = -70f;
    [SerializeField] private float maxSpacing = 30f;

    public void UpdateCardSpacing()
    {
        int cardCount = cardContainer.childCount;

        if (cardCount <= 1)
        {
            layoutGroup.spacing = 0;
            return;
        }

        float panelWidth = cardContainer.rect.width;

        float spacing =
            (panelWidth - (cardCount * cardWidth))
            / (cardCount - 1);

        // Clamp the spacing
        spacing = Mathf.Clamp(
            spacing,
            minSpacing,
            maxSpacing
        );

        layoutGroup.spacing = spacing;
    }
}
