using HomeServices.Application.Commands.Bookings;
using HomeServices.Application.DTOs;
using HomeServices.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HomeServices.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingsController(IMediator mediator) : ControllerBase
{
    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>Get all bookings for the logged-in client</summary>
    [HttpGet("my")]
    [Authorize(Roles = "Client")]
    [ProducesResponseType(typeof(IEnumerable<BookingDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyBookings(CancellationToken ct)
    {
        var result = await mediator.Send(new GetClientBookingsQuery(CurrentUserId), ct);
        return Ok(result);
    }

    /// <summary>Get all bookings assigned to the logged-in provider</summary>
    [HttpGet("provider")]
    [Authorize(Roles = "Provider")]
    [ProducesResponseType(typeof(IEnumerable<BookingDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProviderBookings(
        [FromQuery] Guid providerProfileId, CancellationToken ct)
    {
        var result = await mediator.Send(new GetProviderBookingsQuery(providerProfileId), ct);
        return Ok(result);
    }

    /// <summary>Create a new booking request</summary>
    [HttpPost]
    [Authorize(Roles = "Client")]
    [ProducesResponseType(typeof(BookingDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateBooking(
        [FromBody] CreateBookingRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new CreateBookingCommand(CurrentUserId, request), ct);
        return CreatedAtAction(nameof(GetMyBookings), new { id = result.Id }, result);
    }

    /// <summary>Update booking status (confirm, cancel, complete)</summary>
    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(typeof(BookingDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus(
        Guid id,
        [FromBody] UpdateBookingStatusRequest request,
        CancellationToken ct)
    {
        var result = await mediator.Send(
            new UpdateBookingStatusCommand(id, CurrentUserId, request), ct);
        return Ok(result);
    }
}
