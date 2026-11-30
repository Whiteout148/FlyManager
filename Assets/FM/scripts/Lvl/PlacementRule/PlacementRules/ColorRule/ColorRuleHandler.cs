using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorRuleHandler : IRuleHandler
{
    public bool TryCombine(Unit unit, SeatingPlace place)
    {
        if (unit.TryGetComponent(out Paintable unitPaintable) && place.TryGetComponent(out Paintable placePaintable))
        {
            if (unitPaintable.CurrentColor == placePaintable.CurrentColor)
            {

                return true;
            }
        }

        return false;
    }
}
