using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using UnityEngine;

public abstract class PlacementRule : ScriptableObject
{
    [SerializeField] private bool _containsUI;
    [SerializeField] private RuleFilteringState _filterState;
    [SerializeField] private List<int> _unitIndexes;
    [SerializeField] private List<int> _placeIndexes;

    public bool ContainsUI => _containsUI;
    public RuleFilteringState FilterState => _filterState;
    public IReadOnlyList<int> UnitIndexes => _unitIndexes;
    public IReadOnlyList<int> PlaceIndexes => _placeIndexes;

    public virtual IUIRealizeRule CreateUIRealizer()
    {
        return null;
    }

    public abstract IRealizeRule CreateRealizer();
    public abstract IRuleHandler CreateHandler(List<Unit> units, List<SeatingPlace> places);

    public List<Unit> FiltUnits(List<Unit> units)
    {
        List<Unit> result = new List<Unit>();

        for (int i = 0; i < units.Count; i++)
        {
            bool contains = _unitIndexes.Contains(i);

            if (_filterState == RuleFilteringState.Include && contains || _filterState == RuleFilteringState.Exclude && !contains)
            {
                result.Add(units[i]);
            }
        }

        return result;
    }

    public List<SeatingPlace> FiltPlaces(List<SeatingPlace> places)
    {
        List<SeatingPlace> result = new List<SeatingPlace>();

        for (int i = 0; i < places.Count; i++)
        {
            bool contains = _placeIndexes.Contains(i);

            if (_filterState == RuleFilteringState.Include && contains || _filterState == RuleFilteringState.Exclude && !contains)
            {
                result.Add(places[i]);
            }
        }

        return result;
    }
}
