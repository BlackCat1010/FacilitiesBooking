using Microsoft.AspNetCore.Identity;

namespace FacilitiesBooking.Web.Models;

public class ApplicationUser : IdentityUser<int>
{
    public string Name { get; set; } = string.Empty;

    public ICollection<Booking> Bookings { get; set; } = [];

}