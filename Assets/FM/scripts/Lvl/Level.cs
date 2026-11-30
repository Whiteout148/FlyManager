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
    private PlacementHandler _placementHandler;
    private PathFinder _finder;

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
        Debug.Log(unit.transform.gameObject.name + " hitt");

        SeatingPlace place;

        if (_placementHandler.TryGetPlace(unit, out place))
        {
            List<Cell> path = new List<Cell>();
            Debug.Log("place getted");

            if (_finder.TryFind(unit, out path))
            {
                Debug.Log("path finded");

                place.Switch(States.Captured);
                unit.Move(path, place);
            }
            else
            {
                Debug.Log("path NOT finded");
            }
        }
        else
        {
            Debug.Log("place NOT getted");
        }
    }

    public void Init(List<Unit> units, IReadOnlyList<RuntimeCellsRow> grid, List<SeatingPlace> seatingPlaces, List<SeatingPlace> waitingPlaces, AirPlane plane, PlacementHandler placementHandler, GridOccupancy occupancy)
    {
        _units = units;
        _cells = grid;
        _seatingPlaces = seatingPlaces;
        _waitingPlaces = waitingPlaces;
        _plane = plane;
        _placementHandler = placementHandler;
        _finder = new PathFinder(grid, occupancy);

        _inputReader.Clicked += OnInputGet;
        _raycaster.UnitDetected += OnUnitHit;
    }
}