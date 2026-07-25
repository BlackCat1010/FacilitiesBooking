using FacilitiesBooking.Web.Domain;
using FacilitiesBooking.Web.Models;

namespace FacilitiesBooking.Tests.Domain;

public sealed class BookingRulesTests
{
    private static readonly DateTimeOffset TestDate =
        new(2026, 7, 28, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public void HasOverlap_WhenRequestedBookingIsInsideExistingBooking_ReturnsTrue()
    {
        // Arrange
        var existingBooking = CreateBooking(
            bookingId: 1,
            facilityId: 1,
            startHour: 8,
            endHour: 11);

        var rule = BookingRules.HasOverlap(
            facilityId: 1,
            requestedStartDateTime: TestDate.AddHours(9),
            requestedEndDateTime: TestDate.AddHours(10),
            excludedBookingId: null)
            .Compile();

        // Act
        var result = rule(existingBooking);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void HasOverlap_WhenRequestedBookingPartiallyOverlapsStart_ReturnsTrue()
    {
        // Arrange
        var existingBooking = CreateBooking(
            bookingId: 1,
            facilityId: 1,
            startHour: 9,
            endHour: 11);

        var rule = BookingRules.HasOverlap(
            facilityId: 1,
            requestedStartDateTime: TestDate.AddHours(8),
            requestedEndDateTime: TestDate.AddHours(10))
            .Compile();

        // Act
        var result = rule(existingBooking);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void HasOverlap_WhenRequestedBookingStartsAtExistingEnd_ReturnsFalse()
    {
        // Arrange
        var existingBooking = CreateBooking(
            bookingId: 1,
            facilityId: 1,
            startHour: 8,
            endHour: 9);

        var rule = BookingRules.HasOverlap(
            facilityId: 1,
            requestedStartDateTime: TestDate.AddHours(9),
            requestedEndDateTime: TestDate.AddHours(10))
            .Compile();

        // Act
        var result = rule(existingBooking);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void HasOverlap_WhenFacilityIsDifferent_ReturnsFalse()
    {
        // Arrange
        var existingBooking = CreateBooking(
            bookingId: 1,
            facilityId: 2,
            startHour: 8,
            endHour: 11);

        var rule = BookingRules.HasOverlap(
            facilityId: 1,
            requestedStartDateTime: TestDate.AddHours(9),
            requestedEndDateTime: TestDate.AddHours(10))
            .Compile();

        // Act
        var result = rule(existingBooking);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void HasOverlap_WhenBookingIsExcluded_ReturnsFalse()
    {
        // Arrange
        var existingBooking = CreateBooking(
            bookingId: 5,
            facilityId: 1,
            startHour: 8,
            endHour: 11);

        var rule = BookingRules.HasOverlap(
            facilityId: 1,
            requestedStartDateTime: TestDate.AddHours(9),
            requestedEndDateTime: TestDate.AddHours(10),
            excludedBookingId: 5)
            .Compile();

        // Act
        var result = rule(existingBooking);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void HasOverlap_WhenDifferentBookingIdIsExcluded_ReturnsTrue()
    {
        // Arrange
        var existingBooking = CreateBooking(
            bookingId: 5,
            facilityId: 1,
            startHour: 8,
            endHour: 11);

        var rule = BookingRules.HasOverlap(
            facilityId: 1,
            requestedStartDateTime: TestDate.AddHours(9),
            requestedEndDateTime: TestDate.AddHours(10),
            excludedBookingId: 10)
            .Compile();

        // Act
        var result = rule(existingBooking);

        // Assert
        Assert.True(result);
    }

    private static Booking CreateBooking(
        int bookingId,
        int facilityId,
        int startHour,
        int endHour)
    {
        return new Booking
        {
            BookingId = bookingId,
            FacilityId = facilityId,
            StartDateTime = TestDate.AddHours(startHour),
            EndDateTime = TestDate.AddHours(endHour)
        };
    }
}