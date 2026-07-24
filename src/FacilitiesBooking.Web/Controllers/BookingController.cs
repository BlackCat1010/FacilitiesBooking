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

    public IActionResult Index()
    {
        // TODO: Display the list of bookings
        return View();
    }

    public async Task<IActionResult> Create(CreateBookingRequest request)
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
