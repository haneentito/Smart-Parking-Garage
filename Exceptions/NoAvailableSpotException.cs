namespace ParkingGarage.Exceptions;

public class NoAvailableSpotException : InvalidOperationException
{
	public NoAvailableSpotException(string message) : base(message) { }
}
