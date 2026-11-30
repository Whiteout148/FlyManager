using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RuntimeCellsRow : RowRuntime<Cell>
{
    [SerializeField] private int _offset;

    public int Offset => _offset;

    public void Init(int offset)
    {
        _offset = offset;
    }
}