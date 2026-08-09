using System.Data;
using FacilitiesBooking.Web.Data;
using FacilitiesBooking.Web.DTOs;
using FacilitiesBooking.Web.Models;
using FacilitiesBooking.Web.Domain;
using FacilitiesBooking.Web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FacilitiesBooking.Web.Services;

public interface IBookingService
{
    Task<BookingResponse> CreateBookingAsync(CreateBookingRequest request, CancellationToken cancellationToken = default);
    Task<BookingResponse> UpdateBookingAsync(UpdateBookingRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BookingResponse>> GetBookingListAsync(int userId, CancellationToken cancellationToken = default);
    Task<BookingResponse> GetBookingAsync(int bookingId, CancellationToken cancellationToken = default);
    Task<bool> DeleteBookingAsync(int bookingId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FacilityAvailableSlots>> GetAvailableHourlySlotsAsync(int days = 3, CancellationToken cancellationToken = default);
}

public class BookingService : IBookingService
{
    private readonly IApplicationDbContext _dbContext;

    public BookingService(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<BookingResponse> CreateBookingAsync(CreateBookingRequest request, CancellationToken cancellationToken = default)
    {
        using var transaction = await _dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable,cancellationToken);
        // Validate request
        if (await HasOverlappingBookingAsync(request.FacilityId, request.StartDateTime, request.EndDateTime, cancellationToken: cancellationToken))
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
            UpdatedAt = DateTime.UtcNow,
            User = await _dbContext.Users.SingleAsync(u => u.UserId == request.UserId),
            Facility = await _dbContext.Facilities.SingleAsync(f => f.FacilityId == request.FacilityId)
        });
        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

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

    public async Task<BookingResponse> UpdateBookingAsync(UpdateBookingRequest request, CancellationToken cancellationToken = default)
    {
        // Find the existing booking
        var booking = await _dbContext.Bookings
            .Include(b => b.User)
            .Include(b => b.Facility)
            .SingleAsync(b => b.BookingId == request.BookingId, cancellationToken);

        using var transaction = await _dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable,cancellationToken);

        // Validate
        if (await HasOverlappingBookingAsync(booking.FacilityId, request.StartDateTime, request.EndDateTime, request.BookingId))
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

    public async Task<IReadOnlyList<BookingResponse>> GetBookingListAsync(int userId, CancellationToken cancellationToken = default)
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
            .ToListAsync(cancellationToken);

        return bookings;
    }
    public async Task<BookingResponse> GetBookingAsync(int bookingId, CancellationToken cancellationToken = default)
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
            .FirstOrDefaultAsync(cancellationToken);

        if (booking == null)
        {
            throw new KeyNotFoundException($"Booking with ID {bookingId} not found.");
        }

        return booking;
    }
    public async Task<IReadOnlyList<FacilityAvailableSlots>> GetAvailableHourlySlotsAsync(int days = 3, CancellationToken cancellationToken = default)
{
    var windowStart = DateTimeOffset.Now;
    var windowEnd = windowStart.AddDays(days);

    var facilities = await _dbContext.Facilities.ToListAsync(cancellationToken);
    var bookings = await _dbContext.Bookings
        .Where(b => b.EndDateTime > windowStart && b.StartDateTime < windowEnd)
        .ToListAsync(cancellationToken);

    DateTimeOffset TruncateToHour(DateTimeOffset dt) =>
        new DateTimeOffset(dt.Year, dt.Month, dt.Day, dt.Hour, 0, 0, dt.Offset);

    var start = TruncateToHour(windowStart);
    var results = new List<FacilityAvailableSlots>(facilities.Count);

    foreach (var facility in facilities)
    {
        var facilityBookings = bookings.Where(b => b.FacilityId == facility.FacilityId).ToList();
        var slots = new List<DateTimeOffset>();

        for (var current = start; current < windowEnd; current = current.AddHours(1))
        {
            var slotStart = current;
            var slotEnd = current.AddHours(1);

            var hasOverlap = facilityBookings.Any(b =>
                b.StartDateTime < slotEnd &&
                b.EndDateTime > slotStart);

            if (!hasOverlap)
                slots.Add(slotStart);
        }

        results.Add(new FacilityAvailableSlots
        {
            FacilityId = facility.FacilityId,
            FacilityName = facility.Name,
            AvailableHourlySlots = slots
        });
    }

    return results;
}

public async Task<bool> DeleteBookingAsync(int bookingId, CancellationToken cancellationToken = default)
    {
        var booking = await _dbContext.Bookings.FindAsync(bookingId, cancellationToken);
        if (booking == null)
        {
            throw new KeyNotFoundException($"Booking with ID {bookingId} not found.");
        }

        _dbContext.Bookings.Remove(booking);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true; // Booking deleted successfully
    }
    private async Task<bool> HasOverlappingBookingAsync(int facilityId, DateTimeOffset requestedStartDateTime, DateTimeOffset requestedEndDateTime, int? excludedBookingId = null, CancellationToken cancellationToken = default)
    {
            var overlapPredicate = BookingRules.HasOverlap(
                facilityId,
                requestedStartDateTime,
                requestedEndDateTime,
                excludedBookingId);

        return await _dbContext.Bookings
            .Where(overlapPredicate )
            .AnyAsync(cancellationToken);

    }
    
}