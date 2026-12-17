using System.Collections.Concurrent;
using SafeNest.Api.Dtos;
using SafeNest.Api.Models;

namespace SafeNest.Api.Services;

public class QuoteService : IQuoteService
{
	private readonly ConcurrentDictionary<Guid, Quote> _quotes = new();

	public decimal CalculatePremium(CreateQuoteRequest request)
	{
		ArgumentNullException.ThrowIfNull(request);

		var tripDays = request.EndDate.DayNumber - request.StartDate.DayNumber + 1;
		var destinationMultiplier = GetDestinationMultiplier(request.Destination);
		var ageMultiplier = request.TravelerAge switch
		{
			<= 40 => 1.0m,
			<= 60 => 1.3m,
			_ => 1.8m
		};

		return decimal.Round(5.00m * tripDays * destinationMultiplier * ageMultiplier, 2);
	}

	public Quote Create(CreateQuoteRequest request)
	{
		ArgumentNullException.ThrowIfNull(request);

		var now = DateTime.UtcNow;
		var today = DateOnly.FromDateTime(now);
		var quote = new Quote
		{
			Id = Guid.NewGuid(),
			TravelerAge = request.TravelerAge,
			Destination = request.Destination,
			StartDate = request.StartDate,
			EndDate = request.EndDate,
			Premium = CalculatePremium(request),
			CreatedAt = now,
			ExpiresAt = today.AddDays(30)
		};

		_quotes[quote.Id] = quote;
		return quote;
	}

	public Quote? GetById(Guid id)
	{
		return _quotes.TryGetValue(id, out var quote) ? quote : null;
	}

	private static decimal GetDestinationMultiplier(string destination)
	{
		return destination.Trim().ToUpperInvariant() switch
		{
			"DOMESTIC" => 1.0m,
			"ASIA" => 1.3m,
			"EUROPE" => 1.5m,
			"USA" => 2.5m,
			_ => 1.8m
		};
	}
}
