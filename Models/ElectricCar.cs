
namespace ParkingGarage.Models;

public class ElectricCar : Car
{
    public ElectricCar(string licensePlate)
        : base(licensePlate)
    {
    }

    public override string GetVehicleType()
    {
        return "Electric Car";
    }
}
