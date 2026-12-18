using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIStateSwitcher : MonoBehaviour, IStateUISwitcher
{
    [SerializeField] protected RuleUIShower RuleShower;

    public virtual void OnStateSwitched(States state)
    {

    }
}
