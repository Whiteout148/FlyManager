using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitPlacer : MonoBehaviour
{
    private PathFinder _finder;
    private PlacementHandler _handler;

    public void Init(PathFinder finder, PlacementHandler handler)
    {
        _finder = finder;
        _handler = handler;
    }
}
