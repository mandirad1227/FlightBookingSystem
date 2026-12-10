using FlightBooking.Domain;
using FlightBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FlightBooking.Infrastructure.Persistence;
public class ApplicationDbContext : DbContext
{
  
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options ) : base( options )
    { } 
    //EF Core receives its configuration through dependency injection.
    public DbSet<ApplicationUser> Users => Set<ApplicationUser>();

    //To expose entities for database queries and operations.
    public DbSet<Flight> Flights => Set<Flight>();

    public DbSet<Booking> Bookings => Set<Booking>();

    //To automatically discover and applies IEntityTypeConfiguration < T > classes from the Infrastructure assembly.

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly
            );
    }


}

