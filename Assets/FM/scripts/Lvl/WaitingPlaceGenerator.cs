using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class WaitingPlaceGenerator : MonoBehaviour
{
    [SerializeField] private SeatingPlace _prefab;
    [SerializeField] private float _offset = 2f;

    public List<SeatingPlace> Generate(int count)
    {
        List<SeatingPlace> places = new List<SeatingPlace>();

        for (int i = 0; i < count; i++)
        {
            SeatingPlace place = Instantiate(_prefab, transform);

            place.Init();

            if (place.TryGetComponent(out Paintable paintable))
            {
                place.AddActiveState(new ColorState(paintable, Color.white));
            }

            place.transform.localPosition = Vector3.right * (_offset * i);

            places.Add(place);
        }

        return places;
    }
}
