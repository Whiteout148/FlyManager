using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UnitMover : MonoBehaviour
{
    [SerializeField] private float _speed = 3f;

    private Coroutine _moveingCoroutine;
    public event Action<Cell> CellReached;
    public event Action<Cell> GridEscaped;


    public void Move(List<Cell> cells, SeatingPlace place)
    {
        _moveingCoroutine = StartCoroutine(MoveRoutine(cells, place));
    }

    private IEnumerator MoveRoutine(List<Cell> cells, SeatingPlace place)
    {
        foreach (Cell cell in cells)
        {
            yield return MoveTo(cell.transform.position);
            Debug.Log("Before CellReached");
            CellReached?.Invoke(cell);
            Debug.Log("After CellReached");
            Debug.Log("cell reached: " + cell.gameObject.name);
        }

        GridEscaped?.Invoke(cells[cells.Count - 1]);
        Debug.Log("cell reached: " + cells[cells.Count - 1].gameObject.name);

        yield return MoveTo(place.transform.position);

        _moveingCoroutine = null;
    }

    private IEnumerator MoveTo(Vector3 target)
    {
        while (Vector3.Distance(transform.position, target) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, _speed * Time.deltaTime);

            yield return null;
        }

        transform.position = target;
        Debug.Log("MoveTo finished");
    }
}