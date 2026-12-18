using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[CreateAssetMenu(fileName = "LvlData",menuName = "Lvl/LvlData",order = 1)]
public class LvlData : ScriptableObject
{
    [SerializeField] private List<CellsRow> _grid;
    [SerializeField] private List<PlacementRule> _rules;
    [SerializeField] private List<GenderState> _genders;
    [SerializeField] private SeatingPlace _placePrefab;
    [SerializeField] private PlaneData _planeData;
    [SerializeField] private PlaceUnlockData _unlockData;
    [SerializeField] private int _placesCount;
    [SerializeField] private int _waitingPlacesCount;
 
    public IReadOnlyList<CellsRow> Grid => _grid;
    public IReadOnlyList<PlacementRule> Rules => _rules;
    public IReadOnlyList<GenderState> Genders => _genders;
    public SeatingPlace Place => _placePrefab;
    public PlaneData PlaneData => _planeData;
    public PlaceUnlockData UnlockData => _unlockData;
    public int PlacesCount => _placesCount;
    public int WaitingPlacesCount => _waitingPlacesCount;
}
