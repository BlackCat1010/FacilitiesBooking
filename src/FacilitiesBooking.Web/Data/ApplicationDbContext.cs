using FacilitiesBooking.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace FacilitiesBooking.Web.Data;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<Facility> Facilities { get; }
    DbSet<Booking> Bookings { get; }
    DatabaseFacade Database { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options), IApplicationDbContext
{
    public DbSet<User> Users => Set<User>();

    public DbSet<Facility> Facilities => Set<Facility>();

    public DbSet<Booking> Bookings => Set<Booking>();

    public async override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await base.SaveChangesAsync(cancellationToken);
    }
}