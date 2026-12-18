using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Unit : MonoBehaviour, IStateSwitcher
{
    [SerializeField] private UnitMover _mover;
    [SerializeField] private UnitAnimator _unitAnimator;

    private SeatingPlace _currentPlace;
    private States _currentState;

    public event Action<States> StateChanged;
    public event Action GoToSit;

    public States State => _currentState;

    private void OnEnable()
    {
        _mover.Sitted += OnSitted;
    }

    private void OnDisable()
    {
        _mover.Sitted -= OnSitted;
    }

    private void Awake()
    {
        _currentState = States.InGrid;
    }

    public void Switch(States state)
    {
        _currentState = state;
        StateChanged?.Invoke(_currentState);
    }

    public void OnSeatingPlaceFounded(List<Transform> path, SeatingPlace place)
    {
        GoToPlace(path, place);
        GoToSit?.Invoke();
        Switch(States.Sitted);
    }

    public void OnWaitingPlaceFounded(List<Transform> path, SeatingPlace place)
    {
        GoToPlace(path, place);
        Switch(States.Waiting);
    }

    private void GoToPlace(List<Transform> path, SeatingPlace place)
    {
        if (_currentPlace != null)
        {
            _currentPlace.Switch(States.Active);
        }

        _currentPlace = place;
        _unitAnimator.SetMoving();
        _mover.Move(path, place);
    }

    private void OnSitted(SeatingPlace place)
    {
        place.Switch(States.Captured);
        _unitAnimator.SetSitting();
        transform.parent = place.transform;
        transform.localEulerAngles = Vector3.zero;
    }
}
