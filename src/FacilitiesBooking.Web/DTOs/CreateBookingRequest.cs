namespace FacilitiesBooking.Web.DTOs;

public class CreateBookingRequest
{
    public required string UserId { get; set; }
    public required int FacilityId { get; set; }
    public required DateTimeOffset StartTime { get; set; }
    public required DateTimeOffset EndTime { get; set; }
}