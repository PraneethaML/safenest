using SafeNest.Api.Dtos;
using SafeNest.Api.Models;

namespace SafeNest.Api.Services;

public interface IQuoteService
{
	decimal CalculatePremium(CreateQuoteRequest request);

	Quote Create(CreateQuoteRequest request);

	Quote? GetById(Guid id);
}
