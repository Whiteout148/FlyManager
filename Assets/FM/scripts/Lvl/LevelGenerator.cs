using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [SerializeField] private GridArranger _gridArranger;
    [SerializeField] private LvlData _config;
    [SerializeField] private Level _level;
    [SerializeField] private PlaneGenerator _planeGenerator;
    [SerializeField] private WaitingPlaceGenerator _waitingPlaceGenerator;
    [SerializeField] private UnitData _female;
    [SerializeField] private UnitData _male;

    private void Start()
    {
        Generate(_config);
    }

    private void Generate(LvlData lvlConfig)
    {
        IReadOnlyList<RuntimeCellsRow> grid = _gridArranger.Arrange(lvlConfig.Grid);

        List<Unit> units = new List<Unit>();

        int unitIndex = 0;

        Dictionary<Cell, Unit> occupancyMap = new Dictionary<Cell, Unit>();

        for (int i = 0; i < grid.Count; i++)
        {
            RuntimeCellsRow row = grid[i];

            for (int x = 0; x < row.Count; x++)
            {
                Cell cell = row[x];

                Unit unit;

                switch (lvlConfig.Genders[unitIndex])
                {
                    case GenderState.Male:
                        unit = Instantiate(_male.Prefab, cell.transform.position, Quaternion.identity, transform);
                        break;  

                    case GenderState.Female:
                        unit = Instantiate(_female.Prefab, cell.transform.position, Quaternion.identity, transform);
                        break;

                    default:
                        unit = null;
                        break;
                }

                units.Add(unit);
                occupancyMap.Add(cell, unit);
                unitIndex++;
            }
        }

        AirPlane plane = _planeGenerator.Generate(lvlConfig);
        plane.ShowInside();
        List<SeatingPlace> places = _planeGenerator.PlaceSeats(plane, lvlConfig);
        List<SeatingPlace> waitingPlaces = _waitingPlaceGenerator.Generate(lvlConfig.WaitingPlacesCount);
        List<IRuleHandler> ruleHandlers = new List<IRuleHandler>();

        for (int i = 0; i < lvlConfig.Rules.Count; i++)
        {
            IRealizeRule realizer = lvlConfig.Rules[i].CreateRealizer();
            realizer.Realize(units, places);

            if (lvlConfig.Rules[i].ContainsUI)
            {
                IUIRealizeRule uiRealizer = _config.Rules[i].CreateUIRealizer();
                uiRealizer.Realize(units, places);
            }

            IRuleHandler handler = lvlConfig.Rules[i].CreateHandler(units, places);
            ruleHandlers.Add(handler);
        }

        PlaceUnlocker unlocker = new PlaceUnlocker(places, lvlConfig.UnlockData);
        PlacementHandler placementHandler = new PlacementHandler(ruleHandlers, places, waitingPlaces);
        GridOccupancy gridOccupancy = new GridOccupancy(occupancyMap);
        PathFinder finder = new PathFinder(grid, gridOccupancy);
        PassengerRoute router = new PassengerRoute(plane);
        UnitPlacer placer = new UnitPlacer(finder, placementHandler, router);

        _level.Init(units, grid, places, waitingPlaces, plane, unlocker, placer);
    }
}
