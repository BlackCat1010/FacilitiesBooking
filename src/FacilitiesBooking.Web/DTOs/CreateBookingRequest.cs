using System.ComponentModel.DataAnnotations;

namespace FacilitiesBooking.Web.DTOs;

public class CreateBookingRequest : IValidatableObject
{
    public int UserId { get; set; }
    public int FacilityId { get; set; }
    public required DateTimeOffset StartDateTime { get; set; }
    public required DateTimeOffset EndDateTime { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartDateTime >= EndDateTime)
        {
            yield return new ValidationResult(
                "StartDateTime must be before EndDateTime.",
                [nameof(StartDateTime), nameof(EndDateTime)]
            );
        }
    }
}