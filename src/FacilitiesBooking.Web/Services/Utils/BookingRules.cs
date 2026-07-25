using System.Linq.Expressions;
using FacilitiesBooking.Web.Models;

namespace FacilitiesBooking.Web.Services.Utils;
public static class BookingRules
{
    public static Expression<Func<Booking, bool>> HasOverlap(
        int facilityId,
        DateTimeOffset requestedStartDateTime,
        DateTimeOffset requestedEndDateTime,
        int? excludedBookingId = null)
    {
        return booking =>
            booking.FacilityId == facilityId &&
            (!excludedBookingId.HasValue ||
             booking.BookingId != excludedBookingId.Value) &&
            requestedStartDateTime < booking.EndDateTime &&
            requestedEndDateTime > booking.StartDateTime;
    }
}