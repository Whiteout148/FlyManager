using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GridOccupancy
{
    private readonly Dictionary<Cell, Unit> _occupiedCells = new Dictionary<Cell, Unit>();

    public GridOccupancy(Dictionary<Cell, Unit> occupiedCells)
    {
        _occupiedCells = occupiedCells;

        foreach (Unit unit in _occupiedCells.Values)
        {
            unit.CellReached += OnCellReached;
            unit.GridEscaped += OnGridEscaped;
        }
    }

    private void OnCellReached(Unit unit, Cell newCell)
    {
        Cell oldCell = GetCell(unit);

        if (oldCell != null)
            _occupiedCells.Remove(oldCell);

        _occupiedCells[newCell] = unit;
        Debug.Log($"Unit {unit.name}: {oldCell?.name} -> {newCell.name}");
    }

    private void OnGridEscaped(Unit unit, Cell lastCell)
    {
        unit.CellReached -= OnCellReached;
        unit.GridEscaped -= OnGridEscaped;

        _occupiedCells.Remove(lastCell);
        Debug.Log($"Unit {unit.name} escaped from {lastCell.name}");
    }

    public bool IsOccupied(Cell cell)
    {
        return _occupiedCells.ContainsKey(cell);
    }

    public void Occupy(Cell cell, Unit unit)
    {
        _occupiedCells[cell] = unit;
    }

    public void Release(Cell cell)
    {
        _occupiedCells.Remove(cell);
    }

    public Unit GetUnit(Cell cell)
    {
        _occupiedCells.TryGetValue(cell, out Unit unit);

        return unit;
    }

    public Cell GetCell(Unit unit)
    {
        foreach (var pair in _occupiedCells)
        {
            if (pair.Value == unit)
                return pair.Key;
        }

        return null;
    }
}