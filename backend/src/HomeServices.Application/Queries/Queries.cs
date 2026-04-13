using AutoMapper;
using HomeServices.Application.DTOs;
using HomeServices.Domain.Enums;
using HomeServices.Domain.Interfaces;
using MediatR;

namespace HomeServices.Application.Queries;

// ─── Get Providers (search) ───────────────────────────────────
public record GetProvidersQuery(
    ServiceType? ServiceType,
    string? City,
    decimal? MaxHourlyRate,
    int Page = 1,
    int PageSize = 10) : IRequest<PagedResult<ProviderDto>>;

public class GetProvidersQueryHandler(
    IProviderRepository providerRepo,
    IMapper mapper) : IRequestHandler<GetProvidersQuery, PagedResult<ProviderDto>>
{
    public async Task<PagedResult<ProviderDto>> Handle(GetProvidersQuery query, CancellationToken ct)
    {
        var providers = await providerRepo.SearchAsync(query.ServiceType, query.City, query.MaxHourlyRate, ct);
        var totalCount = providers.Count();
        var paged = providers.Skip((query.Page - 1) * query.PageSize).Take(query.PageSize);

        return new PagedResult<ProviderDto>(
            mapper.Map<IEnumerable<ProviderDto>>(paged),
            totalCount, query.Page, query.PageSize);
    }
}

// ─── Get Provider by ID ───────────────────────────────────────
public record GetProviderByIdQuery(Guid ProviderId) : IRequest<ProviderDto>;

public class GetProviderByIdQueryHandler(
    IProviderRepository providerRepo,
    IMapper mapper) : IRequestHandler<GetProviderByIdQuery, ProviderDto>
{
    public async Task<ProviderDto> Handle(GetProviderByIdQuery query, CancellationToken ct)
    {
        var provider = await providerRepo.GetByIdAsync(query.ProviderId, ct)
            ?? throw new KeyNotFoundException("Provider not found.");
        return mapper.Map<ProviderDto>(provider);
    }
}

// ─── Get Bookings for Client ──────────────────────────────────
public record GetClientBookingsQuery(Guid ClientId) : IRequest<IEnumerable<BookingDto>>;

public class GetClientBookingsQueryHandler(
    IBookingRepository bookingRepo,
    IMapper mapper) : IRequestHandler<GetClientBookingsQuery, IEnumerable<BookingDto>>
{
    public async Task<IEnumerable<BookingDto>> Handle(GetClientBookingsQuery query, CancellationToken ct)
    {
        var bookings = await bookingRepo.GetByClientIdAsync(query.ClientId, ct);
        return mapper.Map<IEnumerable<BookingDto>>(bookings);
    }
}

// ─── Get Bookings for Provider ────────────────────────────────
public record GetProviderBookingsQuery(Guid ProviderProfileId) : IRequest<IEnumerable<BookingDto>>;

public class GetProviderBookingsQueryHandler(
    IBookingRepository bookingRepo,
    IMapper mapper) : IRequestHandler<GetProviderBookingsQuery, IEnumerable<BookingDto>>
{
    public async Task<IEnumerable<BookingDto>> Handle(GetProviderBookingsQuery query, CancellationToken ct)
    {
        var bookings = await bookingRepo.GetByProviderIdAsync(query.ProviderProfileId, ct);
        return mapper.Map<IEnumerable<BookingDto>>(bookings);
    }
}
