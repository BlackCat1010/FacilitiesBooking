using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using FacilitiesBooking.Web.Services;
using FacilitiesBooking.Web.DTOs;
using FacilitiesBooking.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace FacilitiesBooking.Web.Controllers;
public class BookingController : Controller
{
    private readonly IBookingService _bookingService;

    public BookingController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = 1; // Hardcoded for demonstration purposes. In a real application, retrieve this from the authenticated user context.
        var bookings = await _bookingService.GetBookingListAsync(userId);

        var availableSlots = await _bookingService.GetAvailableHourlySlotsAsync();

        IndexViewModel model = new IndexViewModel
        {
            Bookings = bookings,
            AvailableSlots = availableSlots
        };

        return View(model);
    }
    [Authorize]
    [HttpGet]
    public IActionResult Create()
    {
        var SGTnow = DateTime.Now.AddHours(8); // Adjusting to SGT timezone
        var dateHour = SGTnow.Date.AddHours(SGTnow.Hour);
        var request = new CreateBookingRequest
        {
            StartDateTime = dateHour,

            EndDateTime = dateHour.AddHours(1)
        };

        return View(request);
    }
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateBookingRequest request)
    {
        if (!ModelState.IsValid)
        {
            return View(request);
        }

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim is null)
        {
            return Unauthorized();
        }

        var userId = int.Parse(userIdClaim.Value);

        try
        {
            await _bookingService.CreateBookingAsync(userId, request);

            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(request);
        }
    }
    [Authorize]
    [HttpGet("edit/{bookingId}")]
    public async Task<IActionResult> Edit(int bookingId)
    {
        var booking = await _bookingService.GetBookingAsync(bookingId);

        var model = new EditBookingViewModel
        {
            BookingId = booking.BookingId,
            UserName = booking.UserName,
            FacilityName = booking.FacilityName,
            StartDateTime = booking.StartTime,
            EndDateTime = booking.EndTime
        };
        
        return View(model);
    }
    [Authorize]
    [HttpPost("edit/{bookingId}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int bookingId, EditBookingViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var updateRequest = new UpdateBookingRequest
        {
            BookingId = bookingId,
            StartDateTime = model.StartDateTime,
            EndDateTime = model.EndDateTime
        };
        try
        {
            await _bookingService.UpdateBookingAsync(updateRequest);

            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(model);
        }
    }


    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
