using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaneSection : MonoBehaviour
{
    [SerializeField] private List<Transform> _placesPositions;
    [SerializeField] private List<SeatingPlace> _places;
    [SerializeField] private Transform _end;
    [SerializeField] private Transform _unitPose;

    public IReadOnlyList<Transform> Positions => _placesPositions;
    public IReadOnlyList<SeatingPlace> Places => _places;
    public Transform End => _end;
    public Transform UnitPose => _unitPose;

    public void Init(List<SeatingPlace> places)
    {
        _places = places;
    }

    public bool TryGetPlace(SeatingPlace place)
    {
        foreach (var seatingPlace in _places)
        {
            if (place = seatingPlace)
            {
                return true;
            }
        }

        return false;
    }
}
