using FacilitiesBooking.Web.Data;
using FacilitiesBooking.Web.DTOs;
using FacilitiesBooking.Web.Models;
using FacilitiesBooking.Web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FacilitiesBooking.Web.Services;

public interface IBookingService
{
    Task<BookingResponse> CreateBookingAsync(CreateBookingRequest request);
    Task<BookingResponse> UpdateBookingAsync(UpdateBookingRequest request);
    Task<IReadOnlyList<BookingResponse>> GetBookingListAsync(int userId);
    
    Task<BookingResponse> GetBookingAsync(int bookingId);
}

public class BookingService : IBookingService
{
    private readonly IApplicationDbContext _dbContext;

    public BookingService(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<BookingResponse> CreateBookingAsync(CreateBookingRequest request)
    {
        using var transaction = await _dbContext.Database.BeginTransactionAsync();
        // Validate request
        if (await HasOverlappingBookingAsync(request.FacilityId, request.StartDateTime, request.EndDateTime))
        {
            throw new InvalidOperationException("The requested time slot is not available.");
        }

        // Create booking logic
        var booking = _dbContext.Bookings.Add(new Booking
        {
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
        return new BookingResponse
        {
            BookingId = booking.Entity.BookingId,
            UserName = booking.Entity.User.Name,
            FacilityName = booking.Entity.Facility.Name,
            StartTime = request.StartDateTime,
            EndTime = request.EndDateTime
        };
    }

    public async Task<BookingResponse> UpdateBookingAsync(UpdateBookingRequest request)
    {
        // Find the existing booking
        var booking = await _dbContext.Bookings.FindAsync(request.BookingId);
        if (booking == null)
        {
            throw new KeyNotFoundException($"Booking with ID {request.BookingId} not found.");
        }
        using var transaction = await _dbContext.Database.BeginTransactionAsync();

        // Validate
        if (await HasOverlappingBookingAsync(booking.FacilityId, request.StartDateTime, request.EndDateTime))
        {
            throw new InvalidOperationException("The requested time slot is not available.");
        }

        // Update 
        booking.StartDateTime = request.StartDateTime;
        booking.EndDateTime = request.EndDateTime;
        booking.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync();
        await transaction.CommitAsync();


        return new BookingResponse
        {
            BookingId = booking.BookingId,
            UserName = booking.User.Name,
            FacilityName = booking.Facility.Name,
            StartTime = request.StartDateTime,
            EndTime = request.EndDateTime
        };
    }

    public async Task<IReadOnlyList<BookingResponse>> GetBookingListAsync(int userId)
    {
        var bookings = await _dbContext.Bookings
            .Where(b => b.UserId == userId)
            .Select(b => new BookingResponse
            {
                BookingId = b.BookingId,
                UserName = b.User.Name,
                FacilityName = b.Facility.Name,
                StartTime = b.StartDateTime,
                EndTime = b.EndDateTime
            })
            .ToListAsync();

        return bookings;
    }
    public async Task<BookingResponse> GetBookingAsync(int bookingId)
    {
        var booking = await _dbContext.Bookings
            .Where(b => b.BookingId == bookingId)
            .Select(b => new BookingResponse
            {
                BookingId = b.BookingId,
                UserName = b.User.Name,
                FacilityName = b.Facility.Name,
                StartTime = b.StartDateTime,
                EndTime = b.EndDateTime
            })
            .FirstOrDefaultAsync();

        if (booking == null)
        {
            throw new KeyNotFoundException($"Booking with ID {bookingId} not found.");
        }

        return booking;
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