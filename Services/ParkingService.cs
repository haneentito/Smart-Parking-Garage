using ParkingGarage.Exceptions;
using ParkingGarage.Models;
using ParkingGarage.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ParkingGarage.Services;

public class ParkingService
{
    private readonly Garage _garage;
    private readonly IParkingPaymentService _paymentService;

    private readonly List<ParkingSession> _sessions = new();
    private readonly LinkedList<PaymentResult> _payments = new();

    public IReadOnlyList<ParkingSession> Sessions =>
        _sessions.AsReadOnly();

    public IReadOnlyCollection<PaymentResult> Payments =>
        _payments.ToList().AsReadOnly();

    public ParkingService(
        Garage garage,
        IParkingPaymentService paymentService)
    {
        _garage = garage ??
            throw new ArgumentNullException(nameof(garage));

        _paymentService = paymentService ??
            throw new ArgumentNullException(nameof(paymentService));
    }

    // ENTRY
    public ParkingTicket ParkVehicle(
        Vehicle vehicle,
        DateTime entryTime,
        bool needsCharger = false,
        bool hasMonthlyPass = false)
    {
        if (vehicle == null)
            throw new ArgumentNullException(nameof(vehicle));

        if (entryTime == default)
            throw new ArgumentException(
                "Entry time must be valid.");

        if (needsCharger && vehicle is not ElectricCar)
            throw new ArgumentException(
                "Only electric cars can request charging.");

        bool alreadyParked = _sessions.Any(s =>
            s.IsActive &&
            s.Vehicle.LicensePlate == vehicle.LicensePlate);

        if (alreadyParked)
            throw new InvalidOperationException(
                "This vehicle is already parked.");

        ParkingSpot? spot =
            _garage.FindAvailableSpot(vehicle, needsCharger);

        if (spot == null)
            throw new NoAvailableSpotException(
                $"No suitable parking spot is available for {vehicle.GetVehicleType()}.");

        ParkingTicket ticket = new ParkingTicket(entryTime);

        ParkingSession session = new ParkingSession(
            vehicle,
            spot,
            ticket,
            entryTime,
            needsCharger,
            hasMonthlyPass);

        _garage.OccupySpot(spot);
        _sessions.Add(session);

        return ticket;
    }

    // NORMAL EXIT
    public PaymentResult ExitVehicle(
        int ticketId,
        DateTime exitTime)
    {
        ParkingSession? session = _sessions.FirstOrDefault(s =>
            s.Ticket.TicketId == ticketId &&
            s.IsActive);

        if (session == null)
            throw new InvalidOperationException(
                "No active parking session found for this ticket.");

        return CompleteExit(session, exitTime, false);
    }

    // LOST TICKET EXIT
    public PaymentResult ExitWithLostTicket(
        string licensePlate,
        DateTime exitTime)
    {
        if (string.IsNullOrWhiteSpace(licensePlate))
            throw new ArgumentException(
                "License plate cannot be empty.");

        string normalizedPlate = licensePlate.Trim().ToUpper();

        ParkingSession? session = _sessions.FirstOrDefault(s =>
            s.Vehicle.LicensePlate == normalizedPlate &&
            s.IsActive);

        if (session == null)
            throw new InvalidOperationException(
                "No active parking session found for this vehicle.");

        return CompleteExit(session, exitTime, true);
    }

    // SHARED EXIT PROCESS
    private PaymentResult CompleteExit(
        ParkingSession session,
        DateTime exitTime,
        bool isLostTicket)
    {
        if (exitTime == default || exitTime < session.EntryTime)
            throw new ArgumentException(
                "Exit time must be valid and cannot be earlier than entry time.");

        PaymentResult paymentResult =
            _paymentService.ProcessPayment(
                session, exitTime, isLostTicket);

        if (paymentResult == null)
            throw new InvalidOperationException(
                "Payment service returned no result.");

        // Failed payment: session stays active and spot stays occupied.
        if (!paymentResult.IsSuccessful)
            return paymentResult;

        // Successful payment: close session and release the spot.
        _garage.ReleaseSpot(session.Spot);
        session.CloseSession(exitTime);

        _payments.AddLast(paymentResult);

        return paymentResult;
    }

    internal void RestoreSession(ParkingSession session)
    {
        if (session == null) throw new ArgumentNullException(nameof(session));
        if (_sessions.Any(s => s.SessionId == session.SessionId)) throw new InvalidOperationException("Duplicate restored session ID.");
        if (session.IsActive && !session.Spot.IsOccupied) _garage.OccupySpot(session.Spot);
        _sessions.Add(session);
    }

    internal void RestorePayment(PaymentResult payment)
    {
        if (payment == null) throw new ArgumentNullException(nameof(payment));
        _payments.AddLast(payment);
    }

    // ACTIVE SESSIONS
    public IEnumerable<ParkingSession> GetActiveSessions()
    {
        return _sessions.Where(s => s.IsActive);
    }

    // FIND ACTIVE SESSION BY LICENSE PLATE
    public ParkingSession? FindActiveSession(string licensePlate)
    {
        if (string.IsNullOrWhiteSpace(licensePlate))
            return null;

        string normalizedPlate = licensePlate.Trim().ToUpper();

        return _sessions.FirstOrDefault(s =>
            s.Vehicle.LicensePlate == normalizedPlate &&
            s.IsActive);
    }
}