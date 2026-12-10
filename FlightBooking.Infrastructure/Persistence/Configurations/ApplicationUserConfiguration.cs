
using FlightBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlightBooking.Infrastructure.Persistence.Configurations;

public class ApplicationUserConfiguration
    : IEntityTypeConfiguration<ApplicationUser> 
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.HasKey(u => u.Id); // Marks Id as the primary key of the table

        builder.Property(u => u.FirstName) // Configures FirstName as non-nullable and caps its length at 100 characters
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.LastName) //  non-nullable and max length at 100 characters
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(256);

        builder.HasIndex(u => u.Email) // ensures unique email so two row cannot share same email
            .IsUnique();

        builder.Property(u => u.PhoneNumber) // optional
            .HasMaxLength(20);

        builder.Property(u => u.CreatedAt) // created date is required
            .IsRequired();
    }
}

