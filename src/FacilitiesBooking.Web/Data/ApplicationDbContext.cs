using FacilitiesBooking.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace FacilitiesBooking.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    public DbSet<Facility> Facilities => Set<Facility>();

    public DbSet<Booking> Bookings => Set<Booking>();
}