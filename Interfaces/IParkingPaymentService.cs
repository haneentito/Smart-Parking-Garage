using ParkingGarage.Models;

namespace ParkingGarage.Interfaces;

public interface IParkingPaymentService
{
        PaymentResult ProcessPayment(
            ParkingSession session,
            DateTime exitTime,
            bool isLostTicket);
}