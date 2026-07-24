using FacilitiesBooking.Web.DTOs;

namespace FacilitiesBooking.Web.ViewModels;
public class IndexViewModel
{
    public required IReadOnlyList<BookingResponse> Bookings { get; set; }
    public required IReadOnlyList<FacilityAvailableSlots> AvailableSlots { get; set; }
}