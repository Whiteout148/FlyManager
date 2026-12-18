using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;

public class UnitUI : UIStateSwitcher
{
    [SerializeField] private Unit _unit;

    private void OnEnable()
    {
        _unit.StateChanged += OnStateSwitched;
    }

    private void OnDisable()
    {
        _unit.StateChanged -= OnStateSwitched;
    }

    public override void OnStateSwitched(States state)
    {
        switch (state)
        {
            case States.Sitted:
                RuleShower.HideIcons();
                break;
        }
    }
}
