using System;
namespace ParkingGarage.Interfaces;

public interface IPriced
{
    decimal HourlyRate { get; }
}
