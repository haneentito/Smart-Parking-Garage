
namespace ParkingGarage.Models;

public class Motorcycle : Vehicle
{
    public Motorcycle(string licensePlate)
        : base(licensePlate)
    {
    }

    public override string GetVehicleType()
    {
        return "Motorcycle";
    }

    public override decimal HourlyRate => 10m;
}
