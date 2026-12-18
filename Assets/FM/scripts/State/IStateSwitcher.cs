using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IStateSwitcher
{
    event Action<States> StateChanged;
    void Switch(States state);
}
