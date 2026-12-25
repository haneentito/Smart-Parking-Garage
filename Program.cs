using ParkingGarage.Exceptions;
using ParkingGarage.Interfaces;
using ParkingGarage.Models;
using ParkingGarage.Services;

namespace ParkingGarage;

internal static class Program
{
    private const string DataFile = "parking-data.json";
    private static readonly IParkingPaymentService PaymentService = new ParkingPaymentService();
    private static Garage _garage = CreateGarage();
    private static ParkingService _parking = new(_garage, PaymentService);
    private static DateTime _simulatedTime = DateTime.Now;

    private static void Main()
    {
        TryLoadAtStartup();
        bool running = true;
        while (running)
        {
            Console.WriteLine("\n========== SMART PARKING GARAGE ==========");
            Console.WriteLine("1. Park a vehicle");
            Console.WriteLine("2. Exit with ticket");
            Console.WriteLine("3. Exit with lost ticket");
            Console.WriteLine("4. Garage status and availability");
            Console.WriteLine("5. Reports");
            Console.WriteLine("6. Save data");
            Console.WriteLine("7. Load saved data");
            Console.WriteLine("8. Run system tests");
            Console.WriteLine("9. Advance simulated time");
            Console.WriteLine("0. Save and exit");
            Console.WriteLine($"Simulated time: {_simulatedTime:yyyy-MM-dd HH:mm}");
            Console.Write("Choose: ");

            string? choice = Console.ReadLine();
            try
            {
                switch (choice)
                {
                    case "1": ParkVehicle(); break;
                    case "2": ExitWithTicket(); break;
                    case "3": ExitWithLostTicket(); break;
                    case "4": ShowGarageStatus(); break;
                    case "5": ShowReports(); break;
                    case "6": SaveData(); break;
                    case "7": LoadData(); break;
                    case "8": RunSystemTests(); break;
                    case "9": AdvanceSimulatedTime(); break;
                    case "0": SaveData(); running = false; break;
                    default: Console.WriteLine("Invalid menu choice. Select 0-9."); break;
                }
            }
            catch (NoAvailableSpotException ex)
            {
                Console.WriteLine($"Parking unavailable: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Invalid input: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Operation cannot be completed: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }
        Console.WriteLine("Application closed.");
    }

    private static Garage CreateGarage()
    {
        var garage = new Garage("Smart Parking Garage");
        var level1 = new ParkingLevel(1);
        level1.AddSpot(new ParkingSpot(101, SpotSize.Compact, false));
        level1.AddSpot(new ParkingSpot(102, SpotSize.Compact, true));
        var level2 = new ParkingLevel(2);
        level2.AddSpot(new ParkingSpot(201, SpotSize.Motorcycle, false));
        level2.AddSpot(new ParkingSpot(202, SpotSize.Motorcycle, false));
        var level3 = new ParkingLevel(3);
        level3.AddSpot(new ParkingSpot(301, SpotSize.Large, false));
        level3.AddSpot(new ParkingSpot(302, SpotSize.Large, true));
        garage.AddLevel(level1);
        garage.AddLevel(level2);
        garage.AddLevel(level3);
        return garage;
    }

    private static void ParkVehicle()
    {
        Console.WriteLine("Vehicle type: 1-Car  2-Electric Car  3-Motorcycle  4-Van");
        string type = ReadRequired("Type: ");
        string plate = ReadRequired("License plate: ");
        Vehicle vehicle = type switch
        {
            "1" => new Car(plate),
            "2" => new ElectricCar(plate),
            "3" => new Motorcycle(plate),
            "4" => new Van(plate),
            _ => throw new ArgumentException("Unknown vehicle type.")
        };
        bool charger = vehicle is ElectricCar && ReadYesNo("Need charging? (y/n): ");
        bool pass = ReadYesNo("Has monthly pass? (y/n): ");
        DateTime entryTime = _simulatedTime;
        ParkingTicket ticket = _parking.ParkVehicle(vehicle, entryTime, charger, pass);
        ParkingSession session = _parking.FindActiveSession(plate)!;
        ParkingLevel level = _garage.Levels.First(l => l.Spots.Contains(session.Spot));
        Console.WriteLine("PARKING CONFIRMED");
        Console.WriteLine(ticket);
        Console.WriteLine($"Location: Level {level.LevelNumber}, Spot {session.Spot.SpotId}");
        Console.WriteLine($"Entry time: {entryTime}");
    }

    private static void ExitWithTicket()
    {
        int ticketId = ReadInt("Ticket ID: ");
        PaymentResult result = _parking.ExitVehicle(ticketId, _simulatedTime);
        PrintPayment(result);
    }

    private static void ExitWithLostTicket()
    {
        string plate = ReadRequired("License plate: ");
        PaymentResult result = _parking.ExitWithLostTicket(plate, _simulatedTime);
        PrintPayment(result);
    }

    private static void PrintPayment(PaymentResult result)
    {
        if (!result.IsSuccessful)
        {
            Console.WriteLine("Payment failed. Session remains active and the spot remains occupied.");
            return;
        }
        Console.WriteLine(result.Invoice);
        Console.WriteLine($"Payment status: SUCCESS | Payment time: {result.PaymentDate}");
    }

    private static void AdvanceSimulatedTime()
    {
        Console.Write("Advance by how many hours? ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal hours) || hours <= 0)
            throw new ArgumentException("Enter a positive number of hours.");
        _simulatedTime = _simulatedTime.AddHours((double)hours);
        Console.WriteLine($"Simulated time is now {_simulatedTime:yyyy-MM-dd HH:mm}.");
    }

    private static void ShowGarageStatus()
    {
        Console.WriteLine(_garage);
        foreach (ParkingLevel level in _garage.Levels)
        {
            Console.WriteLine($"\n{level}");
            foreach (SpotSize size in Enum.GetValues<SpotSize>())
                Console.WriteLine($"  Available {size}: {level.GetAvailableSpots(size).Count()}");
            foreach (ParkingSpot spot in level.Spots) Console.WriteLine($"  {spot}");
        }
        Console.WriteLine("\nActive sessions:");
        foreach (ParkingSession session in _parking.GetActiveSessions())
            Console.WriteLine($"  {session} | Ticket: {session.Ticket.TicketId}");
    }

    private static void ShowReports()
    {
        DateTime today = _simulatedTime.Date;
        decimal revenue = new DailyRevenueReport(_parking).GetDailyRevenue(today);
        int? busiest = new BusiestHourReport(_parking).GetBusiestHour(today);
        Console.WriteLine($"Revenue for {today:yyyy-MM-dd}: {revenue:C}");
        Console.WriteLine(busiest.HasValue ? $"Busiest entry hour: {busiest:00}:00" : "No entries recorded today.");
        Console.WriteLine("Current occupancy by level:");
        var report = new OccupancyReport();
        foreach (ParkingLevel level in _garage.Levels)
            Console.WriteLine($"  Level {level.LevelNumber}: {report.GetOccupancyRate(level):F1}%");
    }

    private static void SaveData()
    {
        ParkingDataSnapshot snapshot = ParkingPersistence.Capture(_garage, _parking, _simulatedTime);
        new SaveDataManager().SaveData(snapshot, DataFile);
    }

    private static void LoadData()
    {
        ParkingDataSnapshot? snapshot = new LoadDataManager().LoadData<ParkingDataSnapshot>(DataFile);
        if (snapshot == null) { Console.WriteLine("No saved data found; current data was not changed."); return; }
        (Garage garage, ParkingService service) = ParkingPersistence.Restore(snapshot, PaymentService);
        _garage = garage;
        _parking = service;
        _simulatedTime = snapshot.SimulatedTime;
        Console.WriteLine("Saved garage, sessions, occupancy, and payment history restored.");
    }

    private static void TryLoadAtStartup()
    {
        try
        {
            ParkingDataSnapshot? snapshot = new LoadDataManager().LoadData<ParkingDataSnapshot>(DataFile);
            if (snapshot == null) return;
            (_garage, _parking) = ParkingPersistence.Restore(snapshot, PaymentService);
            _simulatedTime = snapshot.SimulatedTime;
            Console.WriteLine("Previous parking state restored.");
        }
        catch (Exception ex) { Console.WriteLine($"Could not restore saved data: {ex.Message}"); }
    }

    private static void RunSystemTests()
    {
        int passed = 0, failed = 0;
        void Check(string name, bool condition)
        {
            if (condition) { passed++; Console.WriteLine($"[PASS] {name}"); }
            else { failed++; Console.WriteLine($"[FAIL] {name}"); }
        }
        bool Throws<T>(Action action) where T : Exception
        {
            try { action(); return false; }
            catch (Exception ex) { return ex is T; }
        }

        DateTime now = new(2026, 12, 25, 10, 0, 0);
        Garage g = CreateGarage();
        ParkingService ps = new(g, PaymentService);
        var bike = new Motorcycle("TEST-BIKE");
        var bikeTicket = ps.ParkVehicle(bike, now);
        Check("Motorcycle receives motorcycle-size spot (Best-Fit)", ps.FindActiveSession("TEST-BIKE")?.Spot.Size == SpotSize.Motorcycle);
        Check("Duplicate active license plate rejected", Throws<InvalidOperationException>(() => ps.ParkVehicle(new Motorcycle("TEST-BIKE"), now)));
        Check("Non-electric vehicle cannot request charger", Throws<ArgumentException>(() => ps.ParkVehicle(new Car("BAD-CHARGE"), now, true)));
        var car = new Car("TEST-CAR");
        var carTicket = ps.ParkVehicle(car, now, false, true);
        var carSession = ps.FindActiveSession("TEST-CAR")!;
        PaymentResult carPay = ps.ExitVehicle(carTicket.TicketId, now.AddHours(2).AddMinutes(30));
        Check("Started hours rounded up (2.5h = 3h)", carPay.Invoice.ChargedHours == 3);
        Check("Monthly pass discount is 20% of parking only", carPay.Discount == 12m && carPay.TotalAmount == 48m);
        Check("Successful payment closes session and releases spot", !carSession.IsActive && !carSession.Spot.IsOccupied);
        var ev = new ElectricCar("TEST-EV");
        var evTicket = ps.ParkVehicle(ev, now, true);
        var evSession = ps.FindActiveSession("TEST-EV")!;
        var evPay = ps.ExitWithLostTicket("TEST-EV", now.AddHours(2));
        Check("Electricity fee charged", evPay.ElectricityFee == 25m);
        Check("Lost ticket penalty charged", evPay.LostTicketPenalty == 100m);
        Check("Invoice total calculated", evPay.TotalAmount == 165m);
        Check("Lost-ticket exit closes session", !evSession.IsActive);
        Check("Daily revenue includes successful payments", new DailyRevenueReport(ps).GetDailyRevenue(now.Date) == 294m);
        Check("Busiest hour reports entry hour", new BusiestHourReport(ps).GetBusiestHour(now.Date) == 10);
        Check("Busiest hour returns null for empty date", new BusiestHourReport(ps).GetBusiestHour(now.Date.AddDays(-1)) == null);
        Check("Occupancy report calculates current level percentage", new OccupancyReport().GetOccupancyRate(g.Levels[1]) == 50d);
        Check("Two interfaces implemented across unrelated class hierarchies",  car is IPriced && carPay.Invoice is IPriced);
        Check("Ticket ID is generated", bikeTicket.TicketId > 1000);
        var shortStayTicket = ps.ParkVehicle(new Motorcycle("SHORT-STAY"), now);
        var shortStay = ps.ExitVehicle(shortStayTicket.TicketId, now.AddMinutes(10));
        Check("Minimum billing duration is one hour", shortStay.Invoice.ChargedHours == 1 && shortStay.TotalAmount == 10m);
        var passEvTicket = ps.ParkVehicle(new ElectricCar("PASS-EV"), now, true, true);
        var passEv = ps.ExitVehicle(passEvTicket.TicketId, now.AddHours(1));
        Check("Monthly pass does not discount electricity fee", passEv.Discount == 4m && passEv.ElectricityFee == 25m && passEv.TotalAmount == 41m);
        var vanTicket = ps.ParkVehicle(new Van("TEST-VAN"), now);
        var vanSession = ps.FindActiveSession("TEST-VAN")!;
        var vanPay = ps.ExitVehicle(vanTicket.TicketId, now.AddHours(1));
        Check("Van uses Large spot and correct hourly rate", vanSession.Spot.Size == SpotSize.Large && vanPay.TotalAmount == 30m);

        var tinyGarage = new Garage("Tiny Test Garage");
        var tinyLevel = new ParkingLevel(1);
        tinyLevel.AddSpot(new ParkingSpot(901, SpotSize.Motorcycle, false));
        tinyGarage.AddLevel(tinyLevel);
        var tinyService = new ParkingService(tinyGarage, PaymentService);
        tinyService.ParkVehicle(new Motorcycle("ONLY-BIKE"), now);
        Check("Custom no-available-spot exception is thrown", Throws<NoAvailableSpotException>(() => tinyService.ParkVehicle(new Van("NO-SPACE"), now)));

        Garage failGarage = CreateGarage();
        var failService = new ParkingService(failGarage, new AlwaysFailPaymentService());
        var failTicket = failService.ParkVehicle(new Car("FAIL-PAY"), now);
        var failSession = failService.FindActiveSession("FAIL-PAY")!;
        var failResult = failService.ExitVehicle(failTicket.TicketId, now.AddHours(1));
        Check("Failed payment keeps session active", !failResult.IsSuccessful && failSession.IsActive);
        Check("Failed payment keeps spot occupied", failSession.Spot.IsOccupied);

        var snapshot = ParkingPersistence.Capture(g, ps, now);
        string testFile = Path.Combine(Path.GetTempPath(), $"parking-test-{Guid.NewGuid():N}.json");
        new SaveDataManager().SaveData(snapshot, testFile);
        ParkingDataSnapshot? loadedSnapshot = new LoadDataManager().LoadData<ParkingDataSnapshot>(testFile);
        Check("JSON file can be saved and loaded", loadedSnapshot != null);
        var restored = ParkingPersistence.Restore(loadedSnapshot!, PaymentService);
        File.Delete(testFile);
        Check("Persistence restores active sessions", restored.Service.GetActiveSessions().Count() == 1);
        Check("Persistence restores occupied spot", restored.Garage.GetTotalAvailableSpots() == g.GetTotalAvailableSpots());
        Check("Persistence preserves active ticket ID", restored.Service.GetActiveSessions().Single().Ticket.TicketId == bikeTicket.TicketId);
        Check("Persistence restores payment history", restored.Service.Payments.Count == ps.Payments.Count);
        Check("Persistence restores revenue report", new DailyRevenueReport(restored.Service).GetDailyRevenue(now.Date) == new DailyRevenueReport(ps).GetDailyRevenue(now.Date));
        Check("Availability is not negative", restored.Garage.GetTotalAvailableSpots() >= 0);
        Console.WriteLine($"\nTEST SUMMARY: {passed} passed, {failed} failed.");
    }

    private static string ReadRequired(string prompt)
    {
        Console.Write(prompt);
        string? value = Console.ReadLine();
        return string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Input cannot be empty.") : value.Trim();
    }
    private static int ReadInt(string prompt) => int.TryParse(ReadRequired(prompt), out int value) && value > 0 ? value : throw new ArgumentException("Enter a positive number.");
    private static bool ReadYesNo(string prompt)
    {
        Console.Write(prompt);
        string? answer = Console.ReadLine()?.Trim().ToLowerInvariant();
        return answer switch { "y" or "yes" => true, "n" or "no" => false, _ => throw new ArgumentException("Enter y or n.") };
    }

    private sealed class AlwaysFailPaymentService : IParkingPaymentService
    {
        private readonly ParkingPaymentService _inner = new();
        public PaymentResult ProcessPayment(ParkingSession session, DateTime exitTime, bool isLostTicket)
        {
            PaymentResult calculated = _inner.ProcessPayment(session, exitTime, isLostTicket);
            return new PaymentResult(calculated.Invoice, false, exitTime);
        }
    }
}



