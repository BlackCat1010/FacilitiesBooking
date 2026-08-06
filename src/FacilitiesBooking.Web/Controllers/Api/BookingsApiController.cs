using System.Security.Claims;
using FacilitiesBooking.Web.DTOs;
using FacilitiesBooking.Web.Models;
using FacilitiesBooking.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FacilitiesBooking.Web.Controllers.Api;
[Authorize]
[ApiController]
[Route("api/bookings")]
public sealed class BookingsApiController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingsApiController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<BookingResponse>>> GetListHandler(
        CancellationToken cancellationToken)
    {
        var userId = 1; // Hardcoded for demonstration purposes. In a real application, retrieve this from the authenticated user context.
        var bookings = await _bookingService.GetBookingListAsync(userId, cancellationToken);

        return Ok(bookings);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookingResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var booking = await _bookingService.GetBookingAsync(
            id,
            cancellationToken);

        if (booking is null)
        {
            return NotFound(new
            {
                message = $"Booking {id} was not found."
            });
        }

        return Ok(booking);
    }

    [HttpPost]
    public async Task<ActionResult<BookingResponse>> Create(
        CreateBookingRequest request,
        CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim is null)
        {
            return Unauthorized();
        }

        var userId = int.Parse(userIdClaim.Value);
        var response = await _bookingService.CreateBookingAsync(
            userId,
            request,
            cancellationToken);

        if (response is null)
        {
            return BadRequest(new
            {
                message = "Failed to create booking."
            });
        }
        return CreatedAtAction(nameof(GetById), new { id = response.BookingId }, response);
    }

    [HttpPut]
    public async Task<ActionResult<BookingResponse>> Update(
        UpdateBookingRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _bookingService.UpdateBookingAsync(
            request,
            cancellationToken);

        if (response is null)
        {
            return NotFound(new
            {
                message = $"Booking {request.BookingId} was not found."
            });
        }

        return Ok(response);
    }
}