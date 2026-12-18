using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RuleUIShower : MonoBehaviour
{
    [SerializeField] private Transform _container;
    [SerializeField] private Image _iconPrefab;
    [SerializeField] private float _spacing = 5f;
    [SerializeField] private List<Image> _icons = new List<Image>();

    public void HideIcons()
    {
        foreach (Image icon in _icons)
        {
            if (icon.TryGetComponent(out Animator animator))
            {
                animator.SetTrigger("Fade");
            }
        }
    }

    public void ShowIcons()
    {
        foreach (Image icon in _icons)
        {
            if (icon.TryGetComponent(out Animator animator))
            {
                animator.SetTrigger("Show");
            }
        }
    }

    public void AddIcon(Sprite icon)
    {
        Image image = Instantiate(_iconPrefab, _container);
        image.sprite = icon;

        _icons.Add(image);

        ArrangeIcons();
    }

    private void ArrangeIcons()
    {
        float totalWidth = 0f;

        foreach (Image icon in _icons)
            totalWidth += icon.rectTransform.sizeDelta.x;

        totalWidth += (_icons.Count - 1) * _spacing;

        float currentX = -totalWidth / 2f;

        foreach (Image icon in _icons)
        {
            RectTransform rect = icon.rectTransform;

            rect.anchoredPosition = new Vector2(currentX + rect.sizeDelta.x / 2f, 0f);

            currentX += rect.sizeDelta.x + _spacing;
        }
    }
}