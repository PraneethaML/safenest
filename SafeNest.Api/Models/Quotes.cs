namespace SafeNest.Api.Models;

public class Quote
{
	public Guid Id { get; set; }
	public int TravelerAge { get; set; }
	public string Destination { get; set; } = string.Empty;
	public DateOnly StartDate { get; set; }
	public DateOnly EndDate { get; set; }
	public decimal Premium { get; set; }
	public DateOnly CreatedAt { get; set; }
	public DateOnly ExpiresAt { get; set; }
}
