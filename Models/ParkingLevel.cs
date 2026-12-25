namespace ParkingGarage.Models;

using System;
using System.Collections.Generic;
using System.Linq;

public class ParkingLevel
{
    private readonly List<ParkingSpot> _spots = new();
    private Garage? _garage;

    public int LevelNumber { get; }

    public IReadOnlyList<ParkingSpot> Spots => _spots.AsReadOnly();

    public ParkingLevel(int levelNumber)
    {
        if (levelNumber <= 0)
            throw new ArgumentException("Level number must be positive.");

        LevelNumber = levelNumber;
    }

    public void AddSpot(ParkingSpot spot)
    {
        if (spot == null)
            throw new ArgumentNullException(nameof(spot));

        if (_spots.Any(s => s.SpotId == spot.SpotId))
            throw new InvalidOperationException(
                $"Spot ID {spot.SpotId} already exists in this level.");

        if (_garage != null && _garage.ContainsSpotId(spot.SpotId))
            throw new InvalidOperationException(
                $"Spot ID {spot.SpotId} already exists in this garage.");

        _spots.Add(spot);
    }

    internal void AttachToGarage(Garage garage)
    {
        _garage = garage;
    }

    public int GetAvailableCount()
    {
        return _spots.Count(s => !s.IsOccupied);
    }

    public IEnumerable<ParkingSpot> GetAvailableSpots(SpotSize size)
    {
        return _spots.Where(s =>
            !s.IsOccupied && s.Size == size);
    }

    public override string ToString()
    {
        return $"Level {LevelNumber} | " +
               $"Available spots: {GetAvailableCount()}";
    }
}