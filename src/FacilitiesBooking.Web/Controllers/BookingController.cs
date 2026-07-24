using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using FacilitiesBooking.Web.Models;
using FacilitiesBooking.Web.Services;
using FacilitiesBooking.Web.DTOs;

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

        return View(bookings);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var now = DateTime.Now;
        var dateHour = now.Date.AddHours(now.Hour);
        var request = new CreateBookingRequest
        {
            StartDateTime = dateHour,

            EndDateTime = dateHour.AddHours(1)
        };

        return View(request);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateBookingRequest request)
    {
        if (!ModelState.IsValid)
        {
            return View(request);
        }

        var response = await _bookingService.CreateBookingAsync(request);
        return View(response);
    }
    [HttpGet("edit/{bookingId}")]
    public async Task<IActionResult> Edit(int bookingId)
    {
        var booking = await _bookingService.GetBookingAsync(bookingId);
        
        return View(booking);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CreateBookingRequest request)
    {
        if (!ModelState.IsValid)
        {
            return View(request);
        }

        var response = await _bookingService.CreateBookingAsync(request);
        return View(response);
    }


    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
