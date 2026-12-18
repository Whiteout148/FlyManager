using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorRuleHandler : IRuleHandler
{
    private List<Unit> _units;
    private List<SeatingPlace> _places;

    public ColorRuleHandler(List<Unit> units, List<SeatingPlace> places)
    {
        _units = units;
        _places = places;
    }

    public bool TryCombine(Unit unit, SeatingPlace place)
    {
        if (!ContainsInRule(unit, place))
            return false;

        if (!_units.Contains(unit) && !_places.Contains(place))
            return true;

        if (unit.TryGetComponent(out Paintable unitPaintable) && place.TryGetComponent(out Paintable placePaintable))
        {
            if (unitPaintable.CurrentColor == placePaintable.CurrentColor)
            {
                return true;
            }
        }

        return false;
    }

    public bool ContainsInRule(Unit unit, SeatingPlace place)
    {
        return !(_units.Contains(unit) ^ _places.Contains(place));
    }
}
