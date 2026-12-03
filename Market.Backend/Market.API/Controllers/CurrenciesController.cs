using Market.Application.Modules.Finance.Currencies.Queries.Convert;
using Market.Application.Modules.Finance.Currencies.Queries.List;
using Market.Application.Modules.Finance.ExchangeRates.Commands.Create;
using Market.Application.Modules.Finance.ExchangeRates.Commands.Delete;
using Market.Application.Modules.Finance.ExchangeRates.Commands.Refresh;
using Market.Application.Modules.Finance.ExchangeRates.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

/// <summary>
/// Provides currency conversion and exchange rate management.
/// BAM is the base currency used for transport operations.
/// </summary>
[ApiController]
[Route("[controller]")]
public class CurrenciesController(ISender sender) : ControllerBase
{
    /// <summary>
    /// Returns enabled currencies with their currently valid exchange rates.
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    public async Task<List<ListCurrenciesQueryDto>> List(
        CancellationToken ct)
    {
        var result = await sender.Send(
            new ListCurrenciesQuery(), ct);

        return result;
    }

    /// <summary>
    /// Converts an amount between two supported currencies.
    /// </summary>
    [HttpGet("convert")]
    [AllowAnonymous]
    public async Task<ConvertCurrencyQueryDto> Convert(
        [FromQuery] ConvertCurrencyQuery query,
        CancellationToken ct)
    {
        var result = await sender.Send(query, ct);

        return result;
    }

    /// <summary>
    /// Returns a paginated exchange rate history.
    /// Only the owner can access exchange rate administration.
    /// </summary>
    [HttpGet("rates")]
    [Authorize(Policy = PolicyNames.Owner)]
    public async Task<PageResult<ListExchangeRatesQueryDto>> ListRates(
        [FromQuery] ListExchangeRatesQuery query,
        CancellationToken ct)
    {
        var result = await sender.Send(query, ct);

        return result;
    }

    /// <summary>
    /// Creates a new exchange rate without modifying historical rates.
    /// </summary>
    [HttpPost("rates")]
    [Authorize(Policy = PolicyNames.Owner)]
    public async Task<ActionResult<int>> CreateRate(
        CreateExchangeRateCommand command,
        CancellationToken ct)
    {
        int id = await sender.Send(command, ct);

        // Return the identifier of the newly created exchange rate.
        return StatusCode(
            StatusCodes.Status201Created,
            new { id });
    }

    /// <summary>
    /// Soft-deletes an existing exchange rate.
    /// </summary>
    [HttpDelete("rates/{id:int}")]
    [Authorize(Policy = PolicyNames.Owner)]
    public async Task DeleteRate(
        int id,
        CancellationToken ct)
    {
        await sender.Send(
            new DeleteExchangeRateCommand
            {
                Id = id
            },
            ct);
    }

    /// <summary>
    /// Retrieves the latest exchange rates from the configured provider.
    /// </summary>
    [HttpPost("rates/refresh")]
    [Authorize(Policy = PolicyNames.Owner)]
    public async Task<RefreshExchangeRatesCommandDto> RefreshRates(
        CancellationToken ct)
    {
        var result = await sender.Send(
            new RefreshExchangeRatesCommand(), ct);

        return result;
    }
}