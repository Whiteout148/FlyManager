using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaceUI : UIStateSwitcher
{
    [SerializeField] private SeatingPlace _place;

    private void OnEnable()
    {
        _place.StateChanged += OnStateSwitched;
    }

    private void OnDisable()
    {
        _place.StateChanged -= OnStateSwitched;
    }

    private void Start()
    {
        RuleShower.HideIcons();
    }

    public override void OnStateSwitched(States state)
    {
        switch (state)
        {
            case States.Inactive:
                RuleShower.HideIcons();
                break;

            case States.Active:
                RuleShower.ShowIcons();
                break;

            case States.Reserved:
                RuleShower.HideIcons();
                break;
        }
    }
}
