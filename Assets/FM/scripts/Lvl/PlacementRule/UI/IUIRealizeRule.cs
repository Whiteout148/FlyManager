using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IUIRealizeRule
{
    void Realize(List<Unit> units, List<SeatingPlace> places);
}
