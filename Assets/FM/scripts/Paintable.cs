using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using UnityEngine;

public class Paintable : MonoBehaviour
{
    [SerializeField] private List<Renderer> _renderers;
    [SerializeField] private List<Renderer> _outline;
    [SerializeField] private string _colorName;
    [SerializeField] private Color _currentColor;

    private MaterialPropertyBlock _propertyBlock;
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

    public void ShowOutline()
    {
        foreach (Renderer outline in _outline)
        {
            outline.enabled = true;
        }
    }

    public void HideOutline()
    {
        foreach (Renderer outline in _outline)
        {
            outline.enabled = false;
        }
    }
}