using System.Collections.Generic;
using UnityEngine;

public class SeatingPlace : MonoBehaviour, IStateSwitcher
{
    private List<IState> _currentStates;
    [SerializeField] private States _currentState;

    private Dictionary<States, List<IState>> _states;
        
    public States State => _currentState;

    public void Init()
    {
        _states = new Dictionary<States, List<IState>>();
        _states.Add(States.Active, new List<IState>());
        _states.Add(States.Inactive, new List<IState>());
        _states.Add(States.Captured, new List<IState>());
    }

    public void AddStates(IState active, IState inactive, IState captured)
    {
        _states[States.Active].Add(active);
        _states[States.Inactive].Add(inactive);
        _states[States.Captured].Add(captured);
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
    }
}
