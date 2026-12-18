using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "GenderRule", menuName = "PlacementRule/GenderRule", order = 1)]
public class GenderRule : PlacementRule
{
    [SerializeField] private List<GenderState> _genders;
    [SerializeField] private Sprite _male;
    [SerializeField] private Sprite _female;

    public IReadOnlyList<GenderState> Genders => _genders;

    public override IRealizeRule CreateRealizer()
    {
        return new GenderRuleRealizer(this);
    }

    public override IRuleHandler CreateHandler(List<Unit> units, List<SeatingPlace> places)
    {
        return new GenderRuleHandler(FiltUnits(units), FiltPlaces(places));
    }

    public override IUIRealizeRule CreateUIRealizer()
    {
        return new GenderUIRealizer(this, _male, _female);
    }
}
