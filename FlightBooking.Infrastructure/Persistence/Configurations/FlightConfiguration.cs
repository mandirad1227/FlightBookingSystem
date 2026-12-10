
using FlightBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlightBooking.Infrastructure.Persistence.Configurations;

public class FlightConfiguration
    : IEntityTypeConfiguration<Flight>
{
    public void Configure(EntityTypeBuilder<Flight> builder)
    {
        builder.HasKey(f => f.Id);

        builder.Property(f => f.FlightNumber)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(f => f.Origin)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(f => f.Destination)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(f => f.Price)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(f => f.TotalSeats)
            .IsRequired();

        builder.Property(f => f.BookedSeats)
            .IsRequired();

        builder.Ignore(f => f.AvailableSeats);

        builder.Property(f => f.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.HasIndex(f => new
        {
            f.FlightNumber,
            f.DepartureTime
        }).IsUnique();

        builder.ToTable("Flights", t =>
        {
            t.HasCheckConstraint("CK_Flights_Price",
                "`Price` >= 0");

            t.HasCheckConstraint("CK_Flights_SeatCapacity",
                "`TotalSeats` > 0 AND `BookedSeats` >= 0 AND `BookedSeats` <= `TotalSeats`");

            t.HasCheckConstraint("CK_Flights_Times",
                "`ArrivalTime` > `DepartureTime`");
        });
    }
}
