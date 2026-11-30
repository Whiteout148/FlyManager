using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class UnitPlacer
{
    private PathFinder _finder;
    private PlacementHandler _handler;

    public event Action<SeatingPlace> PlaceCaptured;
    public event Action PlaceNotFound;

    public UnitPlacer(PathFinder finder, PlacementHandler handler)
    {
        _finder = finder;
        _handler = handler;
    }

    public void OnUnitHit(Unit unit)
    {
        Debug.Log(unit.transform.gameObject.name + " hitt");

        SeatingPlace place;

        switch (unit.State)
        {
            case States.InGrid:
                if (TryPlaceUnit(unit))
                {

                }
                break;

            case States.Waiting:
                if (_handler.TryGetPlace(unit, out place))
                {
                    unit.Switch(States.sitted);
                    Send(unit, null, place);
                }
                break;

            case States.sitted:
                break;
        }
    }

    private bool TryPlaceUnit(Unit unit)
    {
        SeatingPlace place;

        if (!_handler.TryGetPlace(unit, out place))
        {
            if (!_handler.TryGetWaitingPlace(unit, out place))
            {
                PlaceNotFound?.Invoke();
                place = null;
                return false;
            }
            else
            {
                unit.Switch(States.Waiting);
            }
        }
        else
        {
            unit.Switch(States.sitted);
        }

        List<Cell> path = new List<Cell>();

        if (_finder.TryFind(unit, out path))
        {
            Send(unit, path, place);
            return true;
        }

        return false;
    }

    private void Send(Unit unit, List<Cell> path, SeatingPlace place)
    {
        place.Switch(States.Captured);
        unit.Move(path, place);
        PlaceCaptured?.Invoke(place);
    }
}
