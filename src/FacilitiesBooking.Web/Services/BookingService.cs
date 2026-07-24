using FacilitiesBooking.Web.Data;
using FacilitiesBooking.Web.DTOs;
using FacilitiesBooking.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace FacilitiesBooking.Web.Services;

public interface IBookingService
{
    Task<CreateBookingResponse> CreateBookingAsync(CreateBookingRequest request);
}

public class BookingService : IBookingService
{
    private readonly IApplicationDbContext _dbContext;

    public BookingService(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<CreateBookingResponse> CreateBookingAsync(CreateBookingRequest request)
    {
        using var transaction = await _dbContext.Database.BeginTransactionAsync();
        // Validate request
        if (await HasOverlappingBookingAsync(request.FacilityId, request.StartDateTime, request.EndDateTime))
        {
            throw new InvalidOperationException("The requested time slot is not available.");
        }

        // Create booking logic
        var bookingId = Guid.NewGuid().GetHashCode();
        var booking = _dbContext.Bookings.Add(new Booking
        {
            BookingId = bookingId,
            UserId = request.UserId,
            FacilityId = request.FacilityId,
            StartDateTime = request.StartDateTime,
            EndDateTime = request.EndDateTime,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        await _dbContext.SaveChangesAsync();
        await transaction.CommitAsync();

        // Return response
        return new CreateBookingResponse
        {
            BookingId = bookingId,
            UserId = request.UserId,
            FacilityId = request.FacilityId,
            StartTime = request.StartDateTime,
            EndTime = request.EndDateTime
        };
    }

    private async Task<bool> HasOverlappingBookingAsync(int facilityId, DateTimeOffset requestedStartDateTime, DateTimeOffset requestedEndDateTime)
    {
        return await _dbContext.Bookings
            .Where(b => b.FacilityId == facilityId &&
                requestedStartDateTime < b.EndDateTime &&
                requestedEndDateTime > b.StartDateTime)
                .AnyAsync();
                // Request: 9-10
                // Booking: 8-11
                // ^ Overlap
    }
}