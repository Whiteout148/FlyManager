using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlacementHandler
{
    private List<IRuleHandler> _handlers;
    private List<SeatingPlace> _planePlaces;
    private List<SeatingPlace> _waitingPlaces;

    public PlacementHandler(List<IRuleHandler> handlers, List<SeatingPlace> planePlaces, List<SeatingPlace> waitingPlaces)
    {
        _handlers = handlers;
        _planePlaces = planePlaces;
        _waitingPlaces = waitingPlaces;
    }

    public bool TryGetPlace(Unit unit, out SeatingPlace place)
    {
        bool isGetPlace = false;

        foreach (var planePlace in _planePlaces)
        {
            bool canSeat = true;

            if (planePlace.State == States.Active)
            {
                foreach (var handler in _handlers)
                {
                    if (!handler.TryCombine(unit, planePlace))
                    {
                        canSeat = false;
                        break;
                    }
                }

                if (canSeat)
                {
                    place = planePlace;
                    isGetPlace = true;
                    return true;
                }
            }
        }

        if (!isGetPlace)
        {
            foreach (var waitingPlace in _waitingPlaces)
            {
                if (waitingPlace.State == States.Active)
                {
                    place = waitingPlace;
                    return true;
                }
            }
        }

        place = null;
        return false;
    }
}