using AutoMapper;
using HomeServices.Application.DTOs;
using HomeServices.Domain.Entities;
using HomeServices.Domain.Interfaces;
using MediatR;

namespace HomeServices.Application.Commands.Providers;

// ─── Create Provider Profile ──────────────────────────────────
public record CreateProviderProfileCommand(Guid UserId, CreateProviderProfileRequest Request) : IRequest<ProviderDto>;

public class CreateProviderProfileCommandHandler(
    IProviderRepository providerRepo,
    IMapper mapper) : IRequestHandler<CreateProviderProfileCommand, ProviderDto>
{
    public async Task<ProviderDto> Handle(CreateProviderProfileCommand cmd, CancellationToken ct)
    {
        var existing = await providerRepo.GetByUserIdAsync(cmd.UserId, ct);
        if (existing is not null)
            throw new InvalidOperationException("Provider profile already exists.");

        var profile = new ProviderProfile
        {
            UserId     = cmd.UserId,
            Bio        = cmd.Request.Bio,
            HourlyRate = cmd.Request.HourlyRate,
            City       = cmd.Request.City,
            Address    = cmd.Request.Address,
            Services   = cmd.Request.Services.Select(s => new ProviderService { ServiceType = s }).ToList()
        };

        await providerRepo.AddAsync(profile, ct);
        await providerRepo.SaveChangesAsync(ct);

        return mapper.Map<ProviderDto>(profile);
    }
}

// ─── Update Provider Profile ──────────────────────────────────
public record UpdateProviderProfileCommand(Guid UserId, UpdateProviderProfileRequest Request) : IRequest<ProviderDto>;

public class UpdateProviderProfileCommandHandler(
    IProviderRepository providerRepo,
    IMapper mapper) : IRequestHandler<UpdateProviderProfileCommand, ProviderDto>
{
    public async Task<ProviderDto> Handle(UpdateProviderProfileCommand cmd, CancellationToken ct)
    {
        var profile = await providerRepo.GetByUserIdAsync(cmd.UserId, ct)
            ?? throw new KeyNotFoundException("Provider profile not found.");

        if (cmd.Request.Bio is not null)         profile.Bio = cmd.Request.Bio;
        if (cmd.Request.HourlyRate is not null)  profile.HourlyRate = cmd.Request.HourlyRate.Value;
        if (cmd.Request.City is not null)        profile.City = cmd.Request.City;
        if (cmd.Request.Address is not null)     profile.Address = cmd.Request.Address;
        if (cmd.Request.IsAvailable is not null) profile.IsAvailable = cmd.Request.IsAvailable.Value;

        if (cmd.Request.Services is not null)
        {
            profile.Services = cmd.Request.Services
                .Select(s => new ProviderService { ProviderProfileId = profile.Id, ServiceType = s })
                .ToList();
        }

        profile.UpdatedAt = DateTime.UtcNow;
        providerRepo.Update(profile);
        await providerRepo.SaveChangesAsync(ct);

        return mapper.Map<ProviderDto>(profile);
    }
}
