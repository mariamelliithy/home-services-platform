using HomeServices.Application.Commands.Providers;
using HomeServices.Application.DTOs;
using HomeServices.Application.Queries;
using HomeServices.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HomeServices.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProvidersController(IMediator mediator) : ControllerBase
{
    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>Search providers by service type, city, and rate</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ProviderDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProviders(
        [FromQuery] ServiceType? serviceType,
        [FromQuery] string? city,
        [FromQuery] decimal? maxHourlyRate,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(
            new GetProvidersQuery(serviceType, city, maxHourlyRate, page, pageSize), ct);
        return Ok(result);
    }

    /// <summary>Get a specific provider profile</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ProviderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProvider(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetProviderByIdQuery(id), ct);
        return Ok(result);
    }

    /// <summary>Create a provider profile (providers only)</summary>
    [HttpPost]
    [Authorize(Roles = "Provider")]
    [ProducesResponseType(typeof(ProviderDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateProfile(
        [FromBody] CreateProviderProfileRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new CreateProviderProfileCommand(CurrentUserId, request), ct);
        return CreatedAtAction(nameof(GetProvider), new { id = result.Id }, result);
    }

    /// <summary>Update own provider profile</summary>
    [HttpPut("me")]
    [Authorize(Roles = "Provider")]
    [ProducesResponseType(typeof(ProviderDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateProfile(
        [FromBody] UpdateProviderProfileRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new UpdateProviderProfileCommand(CurrentUserId, request), ct);
        return Ok(result);
    }
}
