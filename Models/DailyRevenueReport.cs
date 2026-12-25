using ParkingGarage.Services;

namespace ParkingGarage.Models;

public class DailyRevenueReport
{
    private readonly ParkingService _parkingService;

    public DailyRevenueReport(ParkingService parkingService)
    {
        _parkingService = parkingService ??
            throw new ArgumentNullException(nameof(parkingService)); //haneen - cause exception needed 
    }

    public decimal GetDailyRevenue(DateTime date)
    {
        decimal totalRevenue = 0;

        foreach (var payment in _parkingService.Payments)
        {
            if (payment.IsSuccessful &&
                payment.PaymentDate.Date == date.Date)
            {
                totalRevenue += payment.TotalAmount;
            }
        }

        return totalRevenue;
    }
}
