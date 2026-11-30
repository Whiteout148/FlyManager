using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Unit : MonoBehaviour
{
    [SerializeField] private UnitMover _mover;

    public event Action<Unit, Cell> CellReached;
    public event Action<Unit, Cell> GridEscaped;

    private void OnEnable()
    {
        _mover.CellReached += OnCellReached;
        _mover.GridEscaped += OnGridEscaped;
    }

    private void OnDisable()
    {
        _mover.CellReached -= OnCellReached;
        _mover.GridEscaped -= OnGridEscaped;
    }

    private void OnGridEscaped(Cell cell)
    {
        GridEscaped?.Invoke(this, cell);
    }

    private void OnCellReached(Cell cell)
    {
        CellReached?.Invoke(this, cell);
    }

    public void Move(List<Cell> path, SeatingPlace place)
    {
        _mover.Move(path, place);
    }
}
