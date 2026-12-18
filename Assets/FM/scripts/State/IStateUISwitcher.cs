using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IStateUISwitcher 
{
    void OnStateSwitched(States state);
}
