using System;
using System.Threading;

namespace ParkingGarage.Models;

public class ParkingTicket
{
    private static int _nextId = 1000;

    public int TicketId { get; }
    public DateTime IssuedAt { get; }

    internal ParkingTicket(int ticketId, DateTime issuedAt)
    {
        if (ticketId <= 0 || issuedAt == default) throw new ArgumentException("Invalid restored ticket data.");
        TicketId = ticketId; IssuedAt = issuedAt;
        int current; do { current = _nextId; if (current >= ticketId) break; } while (Interlocked.CompareExchange(ref _nextId, ticketId, current) != current);
    }

    public ParkingTicket(DateTime issuedAt)
    {
        if (issuedAt == default)
            throw new ArgumentException(
                "Ticket issue time must be valid.");

        TicketId = Interlocked.Increment(ref _nextId);
        IssuedAt = issuedAt;
    }

    public override string ToString()
    {
        return $"Ticket #{TicketId} | Issued at: {IssuedAt}";
    }
}
