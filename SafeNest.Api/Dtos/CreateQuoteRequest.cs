using System.ComponentModel.DataAnnotations;

namespace SafeNest.Api.Dtos;

public class CreateQuoteRequest : IValidatableObject
{
	[Range(0, 100)]
	public int TravelerAge { get; set; }

	[Required]
	[StringLength(100)]
	public string Destination { get; set; } = string.Empty;

	public DateOnly StartDate { get; set; }

	public DateOnly EndDate { get; set; }

	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
	{
		if (StartDate < DateOnly.FromDateTime(DateTime.Today))
		{
			yield return new ValidationResult(
				"Start date must not be in the past.",
				[nameof(StartDate)]);
		}

		if (EndDate < StartDate)
		{
			// Each yield return adds one error to the output. If no rule fails, the sequence is empty, which means the request is valid. It behaves as if you had a List<ValidationResult> and called list.Add(...), without writing out the list. yield break stops the method early. Here it avoids computing a negative trip length once the end date is already known to be wrong.
			yield return new ValidationResult(
				"End date must not be before start date.",
				[nameof(EndDate)]);
			yield break;
		}

		if (EndDate.DayNumber - StartDate.DayNumber > 180)
		{
			yield return new ValidationResult(
				"Trip length must not exceed 180 days.",
				[nameof(EndDate)]);
		}
	}
}
