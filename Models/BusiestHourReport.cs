using ParkingGarage.Services;

namespace ParkingGarage.Models;

public class BusiestHourReport
{
    private readonly ParkingService _parkingService;

    public BusiestHourReport(ParkingService parkingService)
    {
        _parkingService = parkingService ??
            throw new ArgumentNullException(nameof(parkingService)); // exception
    }

    public int? GetBusiestHour(DateTime date) // by day and int? instead of null
    {
        int[] hours = new int[24];

        foreach (ParkingSession session in _parkingService.Sessions)
        {
            if (session.EntryTime.Date == date.Date) // count sessions per day
            {
                int hour = session.EntryTime.Hour;
                hours[hour]++;
            }
        }

        int busiestHour = 0;
        int maxCount = 0;

        for (int i = 0; i < hours.Length; i++)
        {
            if (hours[i] > maxCount)
            {
                maxCount = hours[i];
                busiestHour = i;
            }
        }

        return maxCount == 0 ? null : busiestHour;
    }
}