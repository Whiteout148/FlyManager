using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GenderRuleRealizer : IRealizeRule
{
    private GenderRule _rule;

    public GenderRuleRealizer(GenderRule rule)
    {
        _rule = rule;
    }

    public void Realize(List<Unit> units, List<SeatingPlace> places)
    {
        units = _rule.FiltUnits(units);
        places = _rule.FiltPlaces(places);

        for (int i = 0; i < places.Count; i++)
        {
            places[i].Switch(States.Inactive);
            GenderState currentState = (_rule.Genders[i] == GenderState.Male) ? GenderState.Male : GenderState.Female;
            Genderable gender = places[i].AddComponent<Genderable>();
            gender.Init(currentState);
        }
    }
}
