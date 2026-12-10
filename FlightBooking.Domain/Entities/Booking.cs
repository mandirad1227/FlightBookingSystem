using FlightBooking.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlightBooking.Domain.Entities;

public class Booking
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public ApplicationUser User { get; set; } = null!;

    public Guid FlightId { get; set; }

    public Flight Flight { get; set; } = null!;

    public int NumberOfPassengers { get; set; }

    public decimal TotalPrice { get; set; }

    public DateTime BookingDate { get; set; }

    public BookingStatus Status { get; set; }

    public string BookingReference { get; set; } = string.Empty;

}
