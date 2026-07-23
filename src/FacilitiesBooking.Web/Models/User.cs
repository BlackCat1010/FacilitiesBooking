namespace FacilitiesBooking.Web.Models;

public class User
{
    public required int UserId { get; set; }

    public required string Name { get; set; }

    public required string Email { get; set; }

    public ICollection<Booking> Bookings { get; set; } = [];
}