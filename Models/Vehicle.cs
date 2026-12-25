using ParkingGarage.Interfaces;

namespace ParkingGarage.Models;

public abstract class Vehicle : IPriced
{
    public string LicensePlate { get; }
    public abstract decimal HourlyRate { get; }

    protected Vehicle(string licensePlate)
    {
        if (string.IsNullOrWhiteSpace(licensePlate))
            throw new ArgumentException("License plate cannot be empty.");
        LicensePlate = licensePlate.Trim().ToUpperInvariant();
    }

    public abstract string GetVehicleType();

    public override string ToString() => $"{GetVehicleType()} - {LicensePlate}";
}