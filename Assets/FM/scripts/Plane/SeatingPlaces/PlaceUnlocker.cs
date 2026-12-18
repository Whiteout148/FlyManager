
using System;
using System.Collections.Generic;
using UnityEngine;

public class PlaceUnlocker
{
    private Dictionary<SeatingPlace, List<SeatingPlace>> _unlockMap = new Dictionary<SeatingPlace, List<SeatingPlace>>();

    private SeatingPlace _currentUnlockerPlace;

    public SeatingPlace CurrentUnlockerPlace => _currentUnlockerPlace;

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

        UpdateCurrentUnlockerPlace();
    }

    public void OnPlaceOccupied(SeatingPlace place)
    {
        if (!_unlockMap.TryGetValue(place, out var places))
            return;

        // Скрываем предыдущую подсветку
        foreach (SeatingPlace unlockPlace in places)
        {
            if (unlockPlace.TryGetComponent(out Paintable paintable))
                paintable.HideOutline();

            unlockPlace.Switch(States.Active);
        }

        // Удаляем обработанный триггер
        _unlockMap.Remove(place);

        UpdateCurrentUnlockerPlace();

        PlacesUnlocked?.Invoke();
    }

    private void UpdateCurrentUnlockerPlace()
    {
        if (_currentUnlockerPlace != null && _unlockMap.TryGetValue(_currentUnlockerPlace, out var previousPlaces))
        {
            foreach (SeatingPlace place in previousPlaces)
            {
                if (place.TryGetComponent(out Paintable paintable))
                    paintable.HideOutline();
            }
        }

        _currentUnlockerPlace = null;

        foreach (var pair in _unlockMap)
        {
            if (pair.Value.Count > 0)
            {
                _currentUnlockerPlace = pair.Key;
                break;
            }
        }

        if (_currentUnlockerPlace != null && _unlockMap.TryGetValue(_currentUnlockerPlace, out var unlockPlaces))
        {
            foreach (SeatingPlace place in unlockPlaces)
            {
                if (place.TryGetComponent(out Paintable paintable))
                    paintable.ShowOutline();
            }
        }
    }
}
