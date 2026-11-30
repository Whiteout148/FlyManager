using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UnlockData", menuName = "Lvl/UnlockData", order = 1)]
public class PlaceUnlockData : ScriptableObject
{
    [SerializeField] private List<int> _placeIndexes;
    [SerializeField] private List<int> _countsToUnlock;
    [SerializeField] private int _initialUnlocks;

    public IReadOnlyList<int> PlaceIndexes => _placeIndexes;
    public IReadOnlyList<int> CountsToUnlock => _countsToUnlock;
    public int InitialUnlocks => _initialUnlocks;
}
