using System;
using System.Collections.Generic;
using UnityEngine;

public class PlaceUnlocker
{
    private Dictionary<SeatingPlace, List<SeatingPlace>> _unlockMap = new Dictionary<SeatingPlace, List<SeatingPlace>>();

    public event Action PlacesUnlocked;

    public PlaceUnlocker(IReadOnlyList<SeatingPlace> places, PlaceUnlockData config)
    {
        if (config.PlaceIndexes.Count != config.CountsToUnlock.Count)
            throw new ArgumentException("Unlock lists must have equal lengths.");

        int nextIndex = config.InitialUnlocks;

        for (int i = 0; i < config.InitialUnlocks; i++)
        {
            places[i].Switch(States.Active);
        }

        for (int i = 0; i < config.PlaceIndexes.Count; i++)
        {
            int triggerIndex = config.PlaceIndexes[i];
            int count = config.CountsToUnlock[i];

            if (triggerIndex < 0 || triggerIndex >= places.Count)
                continue;

            SeatingPlace key = places[triggerIndex];

            List<SeatingPlace> unlockPlaces = new List<SeatingPlace>();

            for (int j = 0; j < count && nextIndex < places.Count; j++)
            {
                unlockPlaces.Add(places[nextIndex]);
                nextIndex++;
            }

            _unlockMap.Add(key, unlockPlaces);
        }
    }

    public void OnPlaceOccupied(SeatingPlace place)
    {
        if (!_unlockMap.TryGetValue(place, out var places))
            return;

        for (int i = 0; i < places.Count; i++)
        {
            places[i].Switch(States.Active);
        }

        PlacesUnlocked?.Invoke();
    }
}