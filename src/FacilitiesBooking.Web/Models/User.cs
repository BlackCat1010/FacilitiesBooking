using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FacilitiesBooking.Web.Models;

public class User
{
        [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public required int UserId { get; set; }

    public required string Name { get; set; }

    public required string Email { get; set; }

    public ICollection<Booking> Bookings { get; set; } = [];
}