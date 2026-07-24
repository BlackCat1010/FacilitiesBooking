namespace FacilitiesBooking.Web.DTOs;

public class BookingResponse
{
    public required int BookingId { get; set; }
    public required string UserName { get; set; }
    public required string FacilityName { get; set; }
    public required DateTimeOffset StartTime { get; set; }
    public required DateTimeOffset EndTime { get; set; }
}