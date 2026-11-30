using System;
using UnityEngine;

public class Raycaster : MonoBehaviour
{
    public event Action<Unit> UnitDetected;

    [SerializeField] private Camera _camera;

    public void Cast()
    {
        Ray ray = _camera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Unit unit = hit.collider.GetComponentInParent<Unit>();

            if (unit != null)
                UnitDetected?.Invoke(unit);
        }
    }
}