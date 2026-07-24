namespace FacilitiesBooking.Web.DTOs;

public class CreateBookingRequest
{
    public required int UserId { get; set; }
    public required int FacilityId { get; set; }
    public required DateTimeOffset StartDateTime { get; set; }
    public required DateTimeOffset EndDateTime { get; set; }
}