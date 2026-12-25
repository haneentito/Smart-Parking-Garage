namespace ParkingGarage.Models;

public class ParkingSpot
{
    public int SpotId { get; }
    public SpotSize Size { get; }
    public bool HasCharger { get; }
    public bool IsOccupied { get; private set; }

    public ParkingSpot(int spotId, SpotSize size, bool hasCharger)
    {
        if (spotId <= 0)
            throw new ArgumentException("Spot ID must be positive.");

        if (!Enum.IsDefined(typeof(SpotSize), size))
            throw new ArgumentException("Invalid parking spot size.");

        SpotId = spotId;
        Size = size;
        HasCharger = hasCharger;
        IsOccupied = false;
    }

    public void Occupy()
    {
        if (IsOccupied)
            throw new InvalidOperationException(
                "This parking spot is already occupied.");

        IsOccupied = true;
    }

    public void Release()
    {
        if (!IsOccupied)
            throw new InvalidOperationException(
                "This parking spot is already available.");

        IsOccupied = false;
    }

    public override string ToString()
    {
        return $"Spot #{SpotId} | Size: {Size} | " +
               $"Charger: {HasCharger} | Occupied: {IsOccupied}";
    }
}