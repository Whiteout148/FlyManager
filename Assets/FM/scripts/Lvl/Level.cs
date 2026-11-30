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

        //Debug.Log(unit.transform.gameObject.name + " hitt");

        //SeatingPlace place;

        //switch (unit.State)
        //{
        //    case States.InGrid:
        //        if (_placementHandler.TryGetPlace(unit, out place))
        //        {
        //            List<Cell> path = new List<Cell>();
        //            Debug.Log("place getted");

        //            if (_finder.TryFind(unit, out path))
        //            {
        //                Debug.Log("path finded");

        //                place.Switch(States.Captured);
        //                _unlocker.OnPlaceOccupied(place);
        //                unit.Move(path, place);
        //            }
        //            else
        //            {
        //                Debug.Log("path NOT finded");
        //            }
        //        }
        //        else
        //        {
        //            Debug.Log("place NOT getted");
        //        }
        //        break;

        //    case States.Waiting:
        //        if (_placementHandler.TryGetPlace(unit, out place))
        //        {
        //            List<Cell> path = new List<Cell>();
        //            Debug.Log("place getted");
        //            place.Switch(States.Captured);
        //            _unlocker.OnPlaceOccupied(place);
        //            unit.Move(path, place);
        //        }
        //        else
        //        {
        //            Debug.Log("place NOT getted");
        //        }
        //        break;

        //    case States.sitted:
        //        break;
        //}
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