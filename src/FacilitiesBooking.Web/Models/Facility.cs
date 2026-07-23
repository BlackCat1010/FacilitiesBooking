namespace FacilitiesBooking.Web.Models;

public class Facility
{
    public required int FacilityId { get; set; }
    public required string Name { get; set; } = null!;
    public required FacilityType FacilityType { get; set; }
    public required int Capacity { get; set; }
    public required DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public required DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}

public enum FacilityType
{
    MeetingRoom,
    Facility
}