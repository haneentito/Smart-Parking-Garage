namespace ParkingGarage.Models;

public class OccupancyReport
{
    public double GetOccupancyRate(ParkingLevel level)
    {
        if (level == null)
            throw new ArgumentNullException(nameof(level)); // haneen

        int totalSpots = level.Spots.Count;
        if (totalSpots == 0)
            return 0;
        int occupiedSpots = 0;
        foreach (ParkingSpot spot in level.Spots)
        {
            if (spot.IsOccupied)
            {
                occupiedSpots++;
            }
        }
        double occupancyRate = (double)occupiedSpots / totalSpots * 100;
        return occupancyRate;
    }
}