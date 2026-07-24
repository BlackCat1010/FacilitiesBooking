using System.ComponentModel.DataAnnotations;

namespace FacilitiesBooking.Web.ViewModels;

public class EditBookingViewModel: IValidatableObject
{
    public required int BookingId { get; set; }
    public required string UserName { get; set; }
    public required string FacilityName { get; set; }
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