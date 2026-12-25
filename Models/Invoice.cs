using ParkingGarage.Interfaces;

namespace ParkingGarage.Models;

public class Invoice : IPriced
{
    public int SessionId { get; }
    public int TicketId { get; }

    public string LicensePlate { get; }
    public string VehicleType { get; }

    public DateTime EntryTime { get; }
    public DateTime ExitTime { get; }

    public TimeSpan ParkingDuration { get; }
    public int ChargedHours { get; }

    public decimal HourlyRate { get; }

    public decimal OriginalParkingFee { get; }
    public decimal Discount { get; }
    public decimal ParkingFeeAfterDiscount { get; }

    public bool HasMonthlyPass { get; }
    public decimal ElectricityFee { get; }
    public decimal LostTicketPenalty { get; }

    public decimal TotalAmount { get; }

    public Invoice(
        ParkingSession session,
        DateTime exitTime,
        int chargedHours,
        decimal hourlyRate,
        decimal originalParkingFee,
        decimal discount,
        decimal electricityFee,
        decimal lostTicketPenalty)
    {
        SessionId = session.SessionId;
        TicketId = session.Ticket.TicketId;

        LicensePlate = session.Vehicle.LicensePlate;
        VehicleType = session.Vehicle.GetVehicleType();

        EntryTime = session.EntryTime;
        ExitTime = exitTime;

        ParkingDuration = exitTime - session.EntryTime;
        ChargedHours = chargedHours;

        HourlyRate = hourlyRate;

        OriginalParkingFee = originalParkingFee;
        Discount = discount;
        ParkingFeeAfterDiscount =
            originalParkingFee - discount;

        HasMonthlyPass = session.HasMonthlyPass;
        ElectricityFee = electricityFee;
        LostTicketPenalty = lostTicketPenalty;

        TotalAmount =
            ParkingFeeAfterDiscount +
            ElectricityFee +
            LostTicketPenalty;
    }

    internal Invoice(int sessionId, int ticketId, string licensePlate, string vehicleType, DateTime entryTime, DateTime exitTime, TimeSpan parkingDuration, int chargedHours, decimal hourlyRate, decimal originalParkingFee, decimal discount, bool hasMonthlyPass, decimal electricityFee, decimal lostTicketPenalty)
    {
        SessionId = sessionId; TicketId = ticketId; LicensePlate = licensePlate; VehicleType = vehicleType;
        EntryTime = entryTime; ExitTime = exitTime; ParkingDuration = parkingDuration; ChargedHours = chargedHours; HourlyRate = hourlyRate;
        OriginalParkingFee = originalParkingFee; Discount = discount; ParkingFeeAfterDiscount = originalParkingFee - discount;
        HasMonthlyPass = hasMonthlyPass; ElectricityFee = electricityFee; LostTicketPenalty = lostTicketPenalty;
        TotalAmount = ParkingFeeAfterDiscount + electricityFee + lostTicketPenalty;
    }

    public override string ToString()
    {
        return
            $"\n========== PARKING INVOICE ==========\n" +
            $"Invoice Session: {SessionId}\n" +
            $"Ticket ID: {TicketId}\n" +
            $"Vehicle: {VehicleType}\n" +
            $"License Plate: {LicensePlate}\n" +
            $"Entry Time: {EntryTime}\n" +
            $"Exit Time: {ExitTime}\n" +
            $"Parking Duration: {ParkingDuration}\n" +
            $"Charged Hours: {ChargedHours}\n" +
            $"Hourly Rate: {HourlyRate} EGP\n" +
            $"Original Parking Fee: {OriginalParkingFee} EGP\n" +
            $"Monthly Pass Discount: {Discount} EGP\n" +
            $"Parking Fee After Discount: {ParkingFeeAfterDiscount} EGP\n" +
            $"Electricity Fee: {ElectricityFee} EGP\n" +
            $"Lost Ticket Penalty: {LostTicketPenalty} EGP\n" +
            $"------------------------------------\n" +
            $"TOTAL: {TotalAmount} EGP\n" +
            $"====================================";
    }
}