using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Repository.Data;

public class AppDbContext:DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
    : base(options)
    {

    }
    public DbSet<Tour> Tours => Set<Tour>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder builder)
{
    var tour = builder.Entity<Tour>();

    const string language = "Turkish_100_CI_AS";

    tour.Property(t => t.Name)
        .HasMaxLength(150)
        .UseCollation(language);

    tour.HasIndex(t => new
    {
        t.Name,
        t.Destination,
        t.StartDate,
        t.Price,
        t.Capacity
    })
    .HasDatabaseName("UX_Tours_Details")
    .IsUnique();

    tour.Property(t => t.Destination)
        .HasMaxLength(100)
        .UseCollation(language);

    tour.Property(t => t.StartDate)
        .HasColumnType("date");

    tour.Property(t => t.Price)
        .HasPrecision(18, 2);

    var booking = builder.Entity<Booking>();

    booking.Property(b => b.CreatedAt)
        .HasColumnType("date");

    booking.Property(b => b.CustomerName)
        .HasMaxLength(100)
        .UseCollation(language);

    booking.HasOne(b => b.Tour)
        .WithMany(t => t.Bookings)
        .HasForeignKey(b => b.TourId)
        .OnDelete(DeleteBehavior.Restrict);

    var user = builder.Entity<User>();

    user.Property(u => u.FullName)
        .HasMaxLength(100);

    user.Property(u => u.Email)
        .HasMaxLength(254)
        .UseCollation("Latin1_General_100_CI_AS");

    user.HasIndex(u => u.Email)
        .IsUnique();

    user.Property(u => u.Password)
        .HasMaxLength(128);
}
}