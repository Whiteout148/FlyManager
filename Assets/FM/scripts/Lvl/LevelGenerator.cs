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

                Unit unit = Instantiate(lvlConfig.Units[unitIndex].Prefab, cell.transform.position, Quaternion.identity, transform);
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
            IRuleHandler handler = lvlConfig.Rules[i].CreateHandler();
            ruleHandlers.Add(handler);
        }

        PlacementHandler placementHandler = new PlacementHandler(ruleHandlers, places, waitingPlaces);
        GridOccupancy gridOccupancy = new GridOccupancy(occupancyMap);
        PlaceUnlocker unlocker = new PlaceUnlocker(places, lvlConfig.UnlockData);
        PathFinder finder = new PathFinder(grid, gridOccupancy);
        UnitPlacer placer = new UnitPlacer(finder, placementHandler);

        _level.Init(units, grid, places, waitingPlaces, plane, unlocker, placer);
    }
}
