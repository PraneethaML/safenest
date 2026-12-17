using Microsoft.AspNetCore.Mvc;
using SafeNest.Api.Dtos;
using SafeNest.Api.Models;
using SafeNest.Api.Services;

namespace SafeNest.Api.Controllers;

[ApiController]
[Route("quotes")]
public class QuotesController(IQuoteService quoteService) : ControllerBase
{
	[HttpPost]
	public ActionResult<Quote> Create([FromBody] CreateQuoteRequest request)
	{
		var quote = quoteService.Create(request);
		return CreatedAtAction(nameof(GetById), new { id = quote.Id }, quote);
	}

	[HttpGet("{id:guid}")]
	public ActionResult<Quote> GetById(Guid id)
	{
		var quote = quoteService.GetById(id);
		return quote is null ? NotFound() : Ok(quote);
	}
}
