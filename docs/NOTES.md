# SafeNest: Project Notes

## 30-second pitch
A travel insurance app (quote, buy, claim) built with
ASP.NET Core 10 to learn .NET, coming from Rails.

## Architecture
- Backend: ASP.NET Core Web API (set up)
- Planned: EF Core, PostgreSQL, Next.js

## Decisions
### GitHub Codespaces for development
- Why: .NET 10 doesn't support my macOS version
- Alternative: upgrade the OS or use another machine
- Trade-off: needs internet, limited free hours
### Why quotes model has DateOnly instead of DateTime?
- Why: a trip starts on a calendar day, not at a moment in time.
  DateTime carries a time and can shift to a different day across
  time zones.
- Kept DateTime (UTC) for CreatedAt and ExpiresAt, since those are
  exact moments.
- Trade-off: "today" depends on the time zone, so the
  "not in the past" validation needs care.
## Problems I solved
- Problem / Cause / Fix / Lesson

## Concepts learned
- Term: my own explanation, Rails equivalent
### DTOs
- A DTO defines what the client may send or receive.
- Separate from the Quote model so clients can't set Premium or Id (over-posting).
- Validation: attributes for single fields, IValidatableObject for multi-field rules.
- Rails comparison: a request DTO does the same job as strong parameters (params.require(:quote).permit(:age, :destination, ...)), but as a class, with validations on it.

### DI lifetimes
- Singleton = one instance for the app; Scoped = one per request; Transient = new each time.
- QuoteService is a singleton only because it holds quotes in memory.
- Will become Scoped when it uses EF Core's DbContext.

## Next steps
- Understand controllers, then build QuotesController


