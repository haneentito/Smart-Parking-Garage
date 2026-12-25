namespace ParkingGarage.Models;

using System;
using System.Collections.Generic;
using System.Linq;

public class Garage
{
    private readonly List<ParkingLevel> _levels = new();

    private const int MaxLevels = 3;

    public string Name { get; }

    public IReadOnlyList<ParkingLevel> Levels =>
        _levels.AsReadOnly();

    public Garage(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Garage name cannot be empty.");

        Name = name;
    }

    public void AddLevel(ParkingLevel level)
    {
        if (level == null)
            throw new ArgumentNullException(nameof(level));

        if (_levels.Count >= MaxLevels)
            throw new InvalidOperationException(
                "Garage cannot have more than 3 levels.");

        if (_levels.Any(l => l.LevelNumber == level.LevelNumber))
            throw new InvalidOperationException(
                $"Level {level.LevelNumber} already exists.");

        if (level.Spots.Any(spot => ContainsSpotId(spot.SpotId)))
            throw new InvalidOperationException(
                "Duplicate spot ID detected in the garage.");

        _levels.Add(level);
        level.AttachToGarage(this);
    }

    internal bool ContainsSpotId(int spotId)
    {
        return _levels.Any(level =>
            level.Spots.Any(spot => spot.SpotId == spotId));
    }

    public int GetTotalAvailableSpots()
    {
        return _levels.Sum(level => level.GetAvailableCount());
    }

    // Finds the best available spot for a vehicle.
    public ParkingSpot? FindAvailableSpot(
        Vehicle vehicle,
        bool needsCharger = false)
    {
        if (vehicle == null)
            throw new ArgumentNullException(nameof(vehicle));

        return _levels
            .SelectMany(level => level.Spots.Select(spot => new
            {
                Level = level,
                Spot = spot
            }))
            .Where(item =>
                !item.Spot.IsOccupied &&
                IsCompatible(vehicle, item.Spot.Size) &&
                (!needsCharger || item.Spot.HasCharger))
            .OrderBy(item => GetSizeRank(item.Spot.Size))
            .ThenBy(item => item.Level.LevelNumber)
            .ThenBy(item => item.Spot.SpotId)
            .Select(item => item.Spot)
            .FirstOrDefault();
    }

    private bool IsCompatible(Vehicle vehicle, SpotSize spotSize)
    {
        return vehicle switch
        {
            Motorcycle => true,

            Car => spotSize == SpotSize.Compact ||
                   spotSize == SpotSize.Large,

            Van => spotSize == SpotSize.Large,

            _ => false
        };
    }

    private int GetSizeRank(SpotSize size)
    {
        return size switch
        {
            SpotSize.Motorcycle => 1,
            SpotSize.Compact => 2,
            SpotSize.Large => 3,
            _ => int.MaxValue
        };
    }

    public void OccupySpot(ParkingSpot spot)
    {
        if (spot == null)
            throw new ArgumentNullException(nameof(spot));

        if (!ContainsSpot(spot))
            throw new ArgumentException(
                "This spot does not belong to this garage.");

        spot.Occupy();
    }

    public void ReleaseSpot(ParkingSpot spot)
    {
        if (spot == null)
            throw new ArgumentNullException(nameof(spot));

        if (!ContainsSpot(spot))
            throw new ArgumentException(
                "This spot does not belong to this garage.");

        spot.Release();
    }

    private bool ContainsSpot(ParkingSpot spot)
    {
        return _levels.Any(level =>
            level.Spots.Contains(spot));
    }

    public override string ToString()
    {
        return $"{Name} | Levels: {_levels.Count} | " +
               $"Available spots: {GetTotalAvailableSpots()}";
    }
}
