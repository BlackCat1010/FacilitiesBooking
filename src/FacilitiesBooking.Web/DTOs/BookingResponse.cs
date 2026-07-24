namespace FacilitiesBooking.Web.DTOs;

public class CreateBookingResponse
{
    public required string BookingId { get; set; }
    public required string UserId { get; set; }
    public required int FacilityId { get; set; }
    public required DateTimeOffset StartTime { get; set; }
    public required DateTimeOffset EndTime { get; set; }
}