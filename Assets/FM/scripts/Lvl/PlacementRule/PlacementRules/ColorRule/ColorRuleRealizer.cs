using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorRuleRealizer : IRealizeRule
{
    private ColorRule _rule;

    public ColorRuleRealizer(ColorRule rule)
    {
        _rule = rule;
    }

    public void Realize(List<Unit> units, List<SeatingPlace> places)
    {
        units = _rule.FiltUnits(units);
        places = _rule.FiltPlaces(places);

        for (int i = 0; i < units.Count; i++)
        {
            if (units[i].TryGetComponent(out Paintable paintable))
            {
                paintable.SetColor(_rule.UnitsColor[i]);
            }
        }

        for (int i = 0; i < places.Count; i++)
        {
            places[i].Switch(States.Inactive);

            if (places[i].TryGetComponent(out Paintable paintable))
            {
                places[i].AddActiveState(new ColorState(paintable, _rule.SeatsColor[i]));
            }
        }
    }
}
