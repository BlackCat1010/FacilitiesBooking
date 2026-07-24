namespace FacilitiesBooking.Web.DTOs;
public class FacilityAvailableSlots
{
    public int FacilityId { get; set; }
    public string FacilityName { get; set; } = null!;
    public List<DateTimeOffset> AvailableHourlySlots { get; set; } = new();
}