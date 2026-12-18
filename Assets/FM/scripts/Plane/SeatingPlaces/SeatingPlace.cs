using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

public class SeatingPlace : MonoBehaviour, IStateSwitcher
{
    [SerializeField] private Color _reservedColor;
    [SerializeField] private Color _capturedColor;
    [SerializeField] private Color _inactiveColor;
    [SerializeField] private Paintable _paintable;

    private List<IState> _currentStates;
    private Dictionary<States, List<IState>> _states;
    [SerializeField] private States _currentState;

    public States State => _currentState;

    public event Action<States> StateChanged;

    public void Init()
    {
        _states = new Dictionary<States, List<IState>>();
        _states.Add(States.Active, new List<IState>());
        _states.Add(States.Inactive, new List<IState>());
        _states.Add(States.Reserved, new List<IState>());
        _states.Add(States.Captured, new List<IState>());
        _states[States.Inactive].Add(new ColorState(_paintable, _inactiveColor));
        _states[States.Reserved].Add(new ColorState(_paintable, _reservedColor));
        _states[States.Captured].Add(new ColorState(_paintable, _capturedColor));
    }

    public void AddActiveState(IState active)
    {
        _states[States.Active].Add(active);
    }

    public void Switch(States stateType)
    {
        if (_currentStates != null)
        {
            foreach (var state in _currentStates)
            {
                state.Exit();
            }
        }

        _currentStates = _states[stateType];
        _currentState = stateType;

        foreach (var state in _currentStates)
        {
            state.Enter();
        }

        StateChanged?.Invoke(_currentState);
    }
}
