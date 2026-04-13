using AutoMapper;
using HomeServices.Application.DTOs;
using HomeServices.Domain.Entities;
using HomeServices.Domain.Enums;
using HomeServices.Domain.Interfaces;
using MediatR;

namespace HomeServices.Application.Commands.Bookings;

// ─── Create Booking ───────────────────────────────────────────
public record CreateBookingCommand(Guid ClientId, CreateBookingRequest Request) : IRequest<BookingDto>;

public class CreateBookingCommandHandler(
    IBookingRepository bookingRepo,
    IProviderRepository providerRepo,
    IMapper mapper) : IRequestHandler<CreateBookingCommand, BookingDto>
{
    public async Task<BookingDto> Handle(CreateBookingCommand cmd, CancellationToken ct)
    {
        var provider = await providerRepo.GetByIdAsync(cmd.Request.ProviderProfileId, ct)
            ?? throw new KeyNotFoundException("Provider not found.");

        var booking = new Booking
        {
            ClientId          = cmd.ClientId,
            ProviderProfileId = cmd.Request.ProviderProfileId,
            ServiceType       = cmd.Request.ServiceType,
            ScheduledDate     = cmd.Request.ScheduledDate,
            EstimatedHours    = cmd.Request.EstimatedHours,
            ServiceAddress    = cmd.Request.ServiceAddress,
            Notes             = cmd.Request.Notes,
            TotalPrice        = provider.HourlyRate * cmd.Request.EstimatedHours,
            Status            = BookingStatus.Pending
        };

        await bookingRepo.AddAsync(booking, ct);
        await bookingRepo.SaveChangesAsync(ct);

        return mapper.Map<BookingDto>(booking);
    }
}

// ─── Update Booking Status ────────────────────────────────────
public record UpdateBookingStatusCommand(Guid BookingId, Guid RequesterId, UpdateBookingStatusRequest Request) : IRequest<BookingDto>;

public class UpdateBookingStatusCommandHandler(
    IBookingRepository bookingRepo,
    IMapper mapper) : IRequestHandler<UpdateBookingStatusCommand, BookingDto>
{
    public async Task<BookingDto> Handle(UpdateBookingStatusCommand cmd, CancellationToken ct)
    {
        var booking = await bookingRepo.GetByIdAsync(cmd.BookingId, ct)
            ?? throw new KeyNotFoundException("Booking not found.");

        booking.Status = cmd.Request.Status;

        if (cmd.Request.Status == BookingStatus.Confirmed)
            booking.ConfirmedAt = DateTime.UtcNow;
        else if (cmd.Request.Status == BookingStatus.Completed)
            booking.CompletedAt = DateTime.UtcNow;

        bookingRepo.Update(booking);
        await bookingRepo.SaveChangesAsync(ct);

        return mapper.Map<BookingDto>(booking);
    }
}
