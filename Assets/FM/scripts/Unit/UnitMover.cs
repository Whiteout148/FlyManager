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
        if (_moveingCoroutine != null)
        {
            StopCoroutine(_moveingCoroutine);
            _moveingCoroutine = null;
        }

        if (cells == null)
        {
            _moveingCoroutine = StartCoroutine(Moveing(place.transform.position));
        }
        else
        {
            GridEscaped?.Invoke(cells[0]);
            _moveingCoroutine = StartCoroutine(MoveRoutine(cells, place));
        }
    }

    private IEnumerator MoveRoutine(List<Cell> cells, SeatingPlace place)
    {
        foreach (Cell cell in cells)
        {
            yield return Moveing(cell.transform.position);
        }

        yield return Moveing(place.transform.position);

        _moveingCoroutine = null;
    }

    private IEnumerator Moveing(Vector3 target)
    {
        while (Vector3.Distance(transform.position, target) > 0.01f)
        {
            RotateTowards(target);
            transform.position = Vector3.MoveTowards(transform.position, target, _speed * Time.deltaTime);

            yield return null;
        }

        transform.position = target;
    }

    private void RotateTowards(Vector3 target)
    {
        Vector3 direction = target - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
    }
}