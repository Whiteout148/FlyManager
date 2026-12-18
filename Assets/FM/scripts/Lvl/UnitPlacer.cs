using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using System.Linq;

public class UnitPlacer
{
    private PathFinder _finder;
    private PlacementHandler _handler;
    private PassengerRoute _passengerRoute;

    public event Action<SeatingPlace> PlaceCaptured;
    public event Action PlaceNotFound;

    public UnitPlacer(PathFinder finder, PlacementHandler handler, PassengerRoute router)
    {
        _finder = finder;
        _handler = handler;
        _passengerRoute = router;
    }

    public void OnUnitHit(Unit unit)
    {
        Debug.Log(unit.transform.gameObject.name + " hitt");

        SeatingPlace place;

        switch (unit.State)
        {
            case States.InGrid:
                TryPlaceUnit(unit);
                break;

            case States.Waiting:
                if (_handler.TryGetPlace(unit, out place))
                {
                    SendToSeatingPlace(unit, new List<Transform>(), place);
                }
                break;
        }
    }

    private bool TryPlaceUnit(Unit unit)
    {
        SeatingPlace place;

        States state;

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
                state = States.Waiting;
            }
        }
        else
        {
            state = States.Sitted;
        }

        List<Cell> path = new List<Cell>();

        if (_finder.TryFind(unit, out path))
        {
            List<Transform> transformPath = path.Select(cell => cell.transform).ToList();                  
            _finder.OnGridEscaped(unit, path[0]);

            switch (state)
            {
                case States.Sitted:
                    SendToSeatingPlace(unit, transformPath, place);
                    break;

                case States.Waiting:
                    SendToWaitingPlace(unit, transformPath, place);
                    break;
            }

            return true;
        }

        return false;
    }

    private void SendToSeatingPlace(Unit unit, List<Transform> path, SeatingPlace place)
    {
        path.AddRange(_passengerRoute.GetRoute(place));
        place.Switch(States.Reserved);
        unit.OnSeatingPlaceFounded(path, place);
        PlaceCaptured?.Invoke(place);
    }

    private void SendToWaitingPlace(Unit unit, List<Transform> path, SeatingPlace place)
    {
        place.Switch(States.Reserved);
        unit.OnWaitingPlaceFounded(path, place);
        PlaceCaptured?.Invoke(place);
    }
}
