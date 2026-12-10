using FlightBooking.Domain.Enums;

namespace FlightBooking.Domain.Entities;
public class Flight
{
    public Guid Id { get; set; }

    public string FlightNumber { get; set; } = string.Empty;

    public string Origin { get; set; } = string.Empty;

    public string Destination { get; set; } = string.Empty;

    public DateTime DepartureTime { get; set; }

    public DateTime ArrivalTime { get; set; }

    public decimal Price { get; set; }

    public int TotalSeats { get; set; }

    public int BookedSeats { get; set; }

    public int AvailableSeats => TotalSeats - BookedSeats;

    public FlightStatus Status { get; set; }


    public ICollection<Booking> Bookings { get; set; }
        = new List<Booking>();

}
