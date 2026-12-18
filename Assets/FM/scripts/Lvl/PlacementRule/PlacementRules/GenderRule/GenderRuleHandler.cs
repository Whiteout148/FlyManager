using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GenderRuleHandler : IRuleHandler
{
    private List<Unit> _units;
    private List<SeatingPlace> _places;

    public GenderRuleHandler(List<Unit> units, List<SeatingPlace> places)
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

        if (!unit.TryGetComponent(out Genderable unitGender))
            return false;

        if (!place.TryGetComponent(out Genderable placeGender))
            return false;

        return unitGender.State == placeGender.State;
    }

    public bool ContainsInRule(Unit unit, SeatingPlace place)
    {
        return !(_units.Contains(unit) ^ _places.Contains(place));
    }
}