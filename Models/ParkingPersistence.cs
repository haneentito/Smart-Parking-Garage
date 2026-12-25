using ParkingGarage.Interfaces;
using ParkingGarage.Services;

namespace ParkingGarage.Models;

public static class ParkingPersistence
{
    public static ParkingDataSnapshot Capture(Garage garage, ParkingService service, DateTime? simulatedTime = null)
    {
        var data = new ParkingDataSnapshot { GarageName = garage.Name, SimulatedTime = simulatedTime ?? DateTime.Now };
        foreach (var level in garage.Levels)
            data.Levels.Add(new LevelSnapshot { LevelNumber = level.LevelNumber, Spots = level.Spots.Select(s => new SpotSnapshot { SpotId = s.SpotId, Size = s.Size, HasCharger = s.HasCharger, IsOccupied = s.IsOccupied }).ToList() });
        foreach (var s in service.Sessions)
            data.Sessions.Add(new SessionSnapshot { SessionId = s.SessionId, TicketId = s.Ticket.TicketId, LicensePlate = s.Vehicle.LicensePlate, VehicleType = s.Vehicle.GetVehicleType(), SpotId = s.Spot.SpotId, EntryTime = s.EntryTime, ExitTime = s.ExitTime, UsedCharger = s.UsedCharger, HasMonthlyPass = s.HasMonthlyPass });
        foreach (var p in service.Payments)
        {
            var i = p.Invoice;
            data.Payments.Add(new PaymentSnapshot { IsSuccessful = p.IsSuccessful, PaymentDate = p.PaymentDate, SessionId = i.SessionId, TicketId = i.TicketId, LicensePlate = i.LicensePlate, VehicleType = i.VehicleType, EntryTime = i.EntryTime, ExitTime = i.ExitTime, ParkingDuration = i.ParkingDuration, ChargedHours = i.ChargedHours, HourlyRate = i.HourlyRate, OriginalParkingFee = i.OriginalParkingFee, Discount = i.Discount, HasMonthlyPass = i.HasMonthlyPass, ElectricityFee = i.ElectricityFee, LostTicketPenalty = i.LostTicketPenalty });
        }
        return data;
    }

    public static (Garage Garage, ParkingService Service) Restore(ParkingDataSnapshot data, IParkingPaymentService paymentService)
    {
        var garage = new Garage(data.GarageName);
        var spots = new Dictionary<int, ParkingSpot>();
        foreach (var l in data.Levels)
        {
            var level = new ParkingLevel(l.LevelNumber);
            foreach (var s in l.Spots) { var spot = new ParkingSpot(s.SpotId, s.Size, s.HasCharger); level.AddSpot(spot); spots.Add(s.SpotId, spot); }
            garage.AddLevel(level);
        }
        foreach (var s in data.Levels.SelectMany(l => l.Spots).Where(s => s.IsOccupied))
            spots[s.SpotId].Occupy();
        var service = new ParkingService(garage, paymentService);
        foreach (var s in data.Sessions)
        {
            Vehicle vehicle = CreateVehicle(s.VehicleType, s.LicensePlate);
            var ticket = new ParkingTicket(s.TicketId, s.EntryTime);
            var session = new ParkingSession(s.SessionId, vehicle, spots[s.SpotId], ticket, s.EntryTime, s.ExitTime, s.UsedCharger, s.HasMonthlyPass);
            service.RestoreSession(session);
        }
        foreach (var p in data.Payments)
        {
            var invoice = new Invoice(p.SessionId, p.TicketId, p.LicensePlate, p.VehicleType, p.EntryTime, p.ExitTime, p.ParkingDuration, p.ChargedHours, p.HourlyRate, p.OriginalParkingFee, p.Discount, p.HasMonthlyPass, p.ElectricityFee, p.LostTicketPenalty);
            service.RestorePayment(new PaymentResult(invoice, p.IsSuccessful, p.PaymentDate));
        }
        return (garage, service);
    }

    private static Vehicle CreateVehicle(string type, string plate) => type switch
    {
        "Car" => new Car(plate),
        "Electric Car" => new ElectricCar(plate),
        "Motorcycle" => new Motorcycle(plate),
        "Van" => new Van(plate),
        _ => throw new InvalidDataException($"Unknown vehicle type in saved data: {type}")
    };
}
