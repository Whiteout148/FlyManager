using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathFinder  
{
    private IReadOnlyList<RuntimeCellsRow> _grid;
    private GridOccupancy _occupancy;

    public PathFinder(IReadOnlyList<RuntimeCellsRow> grid, GridOccupancy occupancy)
    {
        _grid = grid;
        _occupancy = occupancy;
    }

    public void OnGridEscaped(Unit unit, Cell cell)
    {
        _occupancy.OnGridEscaped(unit, cell);
    }

    public bool TryFind(Unit unit, out List<Cell> path)
    {
        path = null;

        Cell start = _occupancy.GetCell(unit);

        if (start == null)
            return false;

        Queue<Cell> queue = new Queue<Cell>();
        HashSet<Cell> visited = new HashSet<Cell>();
        Dictionary<Cell, Cell> cameFrom = new Dictionary<Cell, Cell>();

        queue.Enqueue(start);
        visited.Add(start);

        while (queue.Count > 0)
        {
            Cell current = queue.Dequeue();

            if (IsFirstRow(current))
            {
                path = ReconstructPath(current, cameFrom);
                return true;
            }

            foreach (Cell neighbor in GetNeighbors(current))
            {
                if (visited.Contains(neighbor))
                    continue;

                if (_occupancy.IsOccupied(neighbor))
                    continue;

                visited.Add(neighbor);
                cameFrom.Add(neighbor, current);

                queue.Enqueue(neighbor);
            }
        }

        return false;
    }

    private bool IsFirstRow(Cell cell)
    {
        return _grid[0].Contains(cell);
    }

    private List<Cell> ReconstructPath(Cell current, Dictionary<Cell, Cell> cameFrom)
    {
        List<Cell> path = new List<Cell>();

        while (cameFrom.ContainsKey(current))
        {
            path.Add(current);
            current = cameFrom[current];
        }

        path.Add(current);
        path.Reverse();

        return path;
    }

    private IEnumerable<Cell> GetNeighbors(Cell cell)
    {
        for (int y = 0; y < _grid.Count; y++)
        {
            RuntimeCellsRow row = _grid[y];

            for (int x = 0; x < row.Count; x++)
            {
                if (row[x] != cell)
                    continue;

                int globalX = x + row.Offset;

                if (x > 0)
                    yield return row[x - 1];

                if (x < row.Count - 1)
                    yield return row[x + 1];

                if (y > 0)
                {
                    RuntimeCellsRow previousRow = _grid[y - 1];

                    for (int i = 0; i < previousRow.Count; i++)
                    {
                        if (i + previousRow.Offset == globalX)
                            yield return previousRow[i];
                    }
                }

                if (y < _grid.Count - 1)
                {
                    RuntimeCellsRow nextRow = _grid[y + 1];

                    for (int i = 0; i < nextRow.Count; i++)
                    {
                        if (i + nextRow.Offset == globalX)
                            yield return nextRow[i];
                    }
                }

                yield break;
            }
        }
    }
}
