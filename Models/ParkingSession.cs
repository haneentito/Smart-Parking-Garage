using System;
using System.Threading;

namespace ParkingGarage.Models;

public class ParkingSession
{
    private static int _nextSessionId = 0;

    public int SessionId { get; }
    public Vehicle Vehicle { get; }
    public ParkingSpot Spot { get; }
    public ParkingTicket Ticket { get; }

    public DateTime EntryTime { get; }
    public DateTime? ExitTime { get; private set; }

    public bool IsActive => ExitTime == null;

    public bool HasMonthlyPass { get; }
    public bool UsedCharger { get; }

    public ParkingSession(
        Vehicle vehicle,
        ParkingSpot spot,
        ParkingTicket ticket,
        DateTime entryTime,
        bool usedCharger = false,
        bool hasMonthlyPass = false)
    {
        Vehicle = vehicle ??
            throw new ArgumentNullException(nameof(vehicle));

        Spot = spot ??
            throw new ArgumentNullException(nameof(spot));

        Ticket = ticket ??
            throw new ArgumentNullException(nameof(ticket));

        if (entryTime == default)
            throw new ArgumentException(
                "Entry time must be valid.");

        if (ticket.IssuedAt != entryTime)
            throw new ArgumentException(
                "Ticket issue time must match entry time.");

        if (spot.IsOccupied)
            throw new InvalidOperationException(
                "This parking spot is already occupied.");

        if (usedCharger && vehicle is not ElectricCar)
            throw new ArgumentException("Only electric cars can use a charger.");

        if (usedCharger && !spot.HasCharger)
            throw new InvalidOperationException(
                "This parking spot does not have a charger.");

        SessionId = Interlocked.Increment(ref _nextSessionId);

        EntryTime = entryTime;
        UsedCharger = usedCharger;
        HasMonthlyPass = hasMonthlyPass;
    }

    internal ParkingSession(int sessionId, Vehicle vehicle, ParkingSpot spot, ParkingTicket ticket, DateTime entryTime, DateTime? exitTime, bool usedCharger, bool hasMonthlyPass)
    {
        if (sessionId <= 0 || vehicle == null || spot == null || ticket == null || entryTime == default || (exitTime.HasValue && exitTime.Value < entryTime))
            throw new ArgumentException("Invalid restored session data.");
        SessionId = sessionId; Vehicle = vehicle; Spot = spot; Ticket = ticket; EntryTime = entryTime; ExitTime = exitTime; UsedCharger = usedCharger; HasMonthlyPass = hasMonthlyPass;
        int current; do { current = _nextSessionId; if (current >= sessionId) break; } while (Interlocked.CompareExchange(ref _nextSessionId, sessionId, current) != current);
    }

    public void CloseSession(DateTime exitTime)
    {
        if (!IsActive)
            throw new InvalidOperationException(
                "This session is already closed.");

        if (exitTime == default || exitTime < EntryTime)
            throw new ArgumentException(
                "Exit time must be valid and cannot be earlier than entry time.");

        ExitTime = exitTime;
    }

    public TimeSpan GetParkingDuration(DateTime? currentTime = null)
    {
        DateTime endTime = ExitTime ?? currentTime ?? DateTime.Now;

        if (endTime < EntryTime)
            throw new ArgumentException(
                "End time cannot be earlier than entry time.");

        return endTime - EntryTime;
    }

    public override string ToString()
    {
        return $"Session #{SessionId} | " +
               $"{Vehicle.LicensePlate} | " +
               $"Spot: {Spot.SpotId} | " +
               $"Entry: {EntryTime} | " +
               $"Exit: {ExitTime?.ToString() ?? "Still Parked"} | " +
               $"Active: {IsActive} | " +
               $"Monthly Pass: {HasMonthlyPass} | " +
               $"Used Charger: {UsedCharger}";
    }
}
