using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorState : IState
{

    private Paintable _paintable;
    private Color _color;

    public ColorState(Paintable paintable, Color color)
    {
        _paintable = paintable;
        _color = color;
    }

    public ColorState(Paintable paintable)
    {
        _paintable = paintable;
        _color = Color.white;
    }

    public void Enter()
    {
        _paintable.SetColor(_color);
    }

    public void Exit()
    {

    }
}
