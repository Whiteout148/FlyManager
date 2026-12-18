using System.Collections.Generic;
using System.Data;
using UnityEngine;
using UnityEngine.UI;

public class GenderUIRealizer : IUIRealizeRule
{
    private Sprite _male;
    private Sprite _female;
    private GenderRule _rule;

    public GenderUIRealizer(GenderRule rule, Sprite male, Sprite female)
    {
        _male = male;
        _female = female;
        _rule = rule;
    }

    public void Realize(List<Unit> units, List<SeatingPlace> places)
    {
        units = _rule.FiltUnits(units);
        places = _rule.FiltPlaces(places);

        foreach (Unit unit in units)
        {
            AddGenderIcon(unit.gameObject);
        }

        foreach (SeatingPlace place in places)
        {
            place.Switch(States.Inactive);
            AddGenderIcon(place.gameObject);
        }
    }

    private void AddGenderIcon(GameObject target)
    {
        if (!target.TryGetComponent(out Genderable genderable))
        {
            return;
        }

        RuleUIShower shower = target.GetComponentInChildren<RuleUIShower>();

        if (shower == null)
        {
            Debug.Log(target.name + " NOT finded shower");
        }
        else
        {
            Debug.Log(target.name + " finded shower");
        }

        Sprite icon = genderable.State == GenderState.Male ? _male : _female;

        shower.AddIcon(icon);
    }
}