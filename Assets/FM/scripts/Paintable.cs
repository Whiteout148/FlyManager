using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Paintable : MonoBehaviour
{
    [SerializeField] private List<Renderer> _renderers;
    [SerializeField] private string _colorName;

    private MaterialPropertyBlock _propertyBlock;
    [SerializeField] private Color _currentColor;

    public Color CurrentColor => _currentColor;

    private void Awake()
    {
        _propertyBlock = new MaterialPropertyBlock();

        if (_renderers.Count > 0)
            _currentColor = _renderers[0].sharedMaterial.GetColor(_colorName);
    }

    public void SetColor(Color color)
    {
        foreach (Renderer renderer in _renderers)
        {
            renderer.GetPropertyBlock(_propertyBlock);
            _propertyBlock.SetColor(_colorName, color);
            renderer.SetPropertyBlock(_propertyBlock);
        }

        _currentColor = color;
    }

    public void Hide()
    {
        foreach (Renderer renderer in _renderers)
        {
            renderer.enabled = false;
        }
    }

    public void Show()
    {
        foreach (Renderer renderer in _renderers)
        {
            renderer.enabled = true;
        }
    }
}