
namespace ParkingGarage.Models;

public class Van : Vehicle
{
    public Van(string licensePlate)
        : base(licensePlate)
    {
    }

    public override string GetVehicleType()
    {
        return "Van";
    }

    public override decimal HourlyRate => 30m;
}
