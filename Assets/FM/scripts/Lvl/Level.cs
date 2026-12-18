using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using UnityEngine;

public class Level : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private Raycaster _raycaster;

    private List<Unit> _units;
    private IReadOnlyList<RuntimeCellsRow> _cells;
    private List<SeatingPlace> _seatingPlaces;
    private List<SeatingPlace> _waitingPlaces;
    private AirPlane _plane;
    private PlaceUnlocker _unlocker;
    private UnitPlacer _placer;

    private void OnDisable()
    {
        _inputReader.Clicked -= OnInputGet;
        _raycaster.UnitDetected -= OnUnitHit;
    }

    private void OnInputGet()
    {
        _raycaster.Cast();
    }

    private void OnUnitHit(Unit unit)
    {
        _placer.OnUnitHit(unit);        
    }

    public void Init(List<Unit> units, IReadOnlyList<RuntimeCellsRow> grid, List<SeatingPlace> seatingPlaces, List<SeatingPlace> waitingPlaces, AirPlane plane, PlaceUnlocker unlocker, UnitPlacer placer)
    {
        _units = units;
        _cells = grid;
        _seatingPlaces = seatingPlaces;
        _waitingPlaces = waitingPlaces;
        _plane = plane;
        _unlocker = unlocker;
        _placer = placer;

        _inputReader.Clicked += OnInputGet;
        _raycaster.UnitDetected += OnUnitHit;
        _placer.PlaceCaptured += _unlocker.OnPlaceOccupied;
    }
}