using ParkingGarage.Interfaces;
using ParkingGarage.Models;

namespace ParkingGarage.Services;

public class ParkingPaymentService : IParkingPaymentService
{
    private const decimal MonthlyPassDiscountRate = 0.20m;
    private const decimal ElectricityFeePerSession = 25m;
    private const decimal LostTicketPenaltyAmount = 100m;

    public PaymentResult ProcessPayment(
        ParkingSession session,
        DateTime exitTime,
        bool isLostTicket)
    {
        if (session == null)
            throw new ArgumentNullException(nameof(session));

        if (!session.IsActive)
            throw new InvalidOperationException(
                "Cannot process payment for a closed session.");

        if (exitTime == default || exitTime < session.EntryTime)
            throw new ArgumentException(
                "Exit time must be valid and cannot be earlier than entry time.");

        // 1. Calculate parking duration.
        TimeSpan duration = exitTime - session.EntryTime;

        // Minimum one hour. Every started hour is charged.
        int chargedHours = Math.Max(
            1,
            (int)Math.Ceiling(duration.TotalHours));

        // 2. Get vehicle hourly rate.
        decimal hourlyRate = GetHourlyRate(session.Vehicle);

        // 3. Calculate original parking fee.
        decimal originalParkingFee =
            chargedHours * hourlyRate;

        // 4. Apply Monthly Pass discount.
        decimal discount = session.HasMonthlyPass
            ? originalParkingFee * MonthlyPassDiscountRate
            : 0m;

        // 5. Calculate electricity fee.
        decimal electricityFee = session.UsedCharger
            ? ElectricityFeePerSession
            : 0m;

        // 6. Apply Lost Ticket penalty.
        decimal lostTicketPenalty = isLostTicket
            ? LostTicketPenaltyAmount
            : 0m;

        // 7. Create detailed invoice.
        Invoice invoice = new Invoice(
            session,
            exitTime,
            chargedHours,
            hourlyRate,
            originalParkingFee,
            discount,
            electricityFee,
            lostTicketPenalty);

        // 8. Return payment result.
        return new PaymentResult(invoice, true);
    }

    private decimal GetHourlyRate(Vehicle vehicle)
    {
        return vehicle switch
        {
            Motorcycle => 10m,
            ElectricCar => 20m,
            Car => 20m,
            Van => 30m,

            _ => throw new NotSupportedException(
                "Unknown vehicle type.")
        };
    }
}
