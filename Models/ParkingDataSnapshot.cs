namespace ParkingGarage.Models;

public class ParkingDataSnapshot
{
    public string GarageName { get; set; } = "Smart Parking Garage";
    public DateTime SimulatedTime { get; set; } = DateTime.Now;
    public List<LevelSnapshot> Levels { get; set; } = new();
    public List<SessionSnapshot> Sessions { get; set; } = new();
    public List<PaymentSnapshot> Payments { get; set; } = new();
}
public class LevelSnapshot { public int LevelNumber { get; set; } public List<SpotSnapshot> Spots { get; set; } = new(); }
public class SpotSnapshot { public int SpotId { get; set; } public SpotSize Size { get; set; } public bool HasCharger { get; set; } public bool IsOccupied { get; set; } }
public class SessionSnapshot { public int SessionId { get; set; } public int TicketId { get; set; } public string LicensePlate { get; set; } = ""; public string VehicleType { get; set; } = ""; public int SpotId { get; set; } public DateTime EntryTime { get; set; } public DateTime? ExitTime { get; set; } public bool UsedCharger { get; set; } public bool HasMonthlyPass { get; set; } }
public class PaymentSnapshot { public bool IsSuccessful { get; set; } public DateTime PaymentDate { get; set; } public int SessionId { get; set; } public int TicketId { get; set; } public string LicensePlate { get; set; } = ""; public string VehicleType { get; set; } = ""; public DateTime EntryTime { get; set; } public DateTime ExitTime { get; set; } public TimeSpan ParkingDuration { get; set; } public int ChargedHours { get; set; } public decimal HourlyRate { get; set; } public decimal OriginalParkingFee { get; set; } public decimal Discount { get; set; } public bool HasMonthlyPass { get; set; } public decimal ElectricityFee { get; set; } public decimal LostTicketPenalty { get; set; } }
