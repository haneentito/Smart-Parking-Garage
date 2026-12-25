
namespace ParkingGarage.Models;

public class Car : Vehicle
{
    public Car(string licensePlate)
        : base(licensePlate)
    {
    }

    public override string GetVehicleType()
    {
        return "Car";
    }

    public override decimal HourlyRate => 20m;
}
