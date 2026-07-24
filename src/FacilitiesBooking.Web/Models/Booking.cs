using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FacilitiesBooking.Web.Models;

public class Booking
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int BookingId { get; set; }
    public required int UserId { get; set; }
    public required int FacilityId { get; set; }
    public required DateTimeOffset StartDateTime { get; set; }
    public required DateTimeOffset EndDateTime { get; set; }
    public required DateTime CreatedAt { get; set; }
    public required DateTime UpdatedAt { get; set; }
    public User User { get; set; } = null!;
    public Facility Facility { get; set; } = null!;

}