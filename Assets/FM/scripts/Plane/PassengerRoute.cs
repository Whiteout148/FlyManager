
using System;
using System.Collections.Generic;
using UnityEngine;

public class PassengerRoute
{
    private AirPlane _plane;

    public PassengerRoute(AirPlane plane)
    {
        _plane = plane;
    }

    public IReadOnlyList<Transform> GetRoute(SeatingPlace place)
    {
        if (place == null)
            throw new ArgumentNullException(nameof(place));

        List<Transform> route = new List<Transform>();

        foreach (Transform position in _plane.Positions)
        {
            route.Add(position);
        }

        foreach (PlaneSection section in _plane.Sections)
        {
            foreach (SeatingPlace sectionPlace in section.Places)
            {
                if (sectionPlace == place)
                {
                    route.Add(section.UnitPose);

                    return route;
                }
            }
        }

        throw new ArgumentException("Place does not belong to this airplane.",nameof(place));
    }
}
