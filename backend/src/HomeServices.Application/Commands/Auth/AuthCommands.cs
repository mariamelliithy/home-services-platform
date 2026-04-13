using HomeServices.Application.DTOs;
using HomeServices.Application.Interfaces;
using HomeServices.Domain.Entities;
using HomeServices.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace HomeServices.Application.Commands.Auth;

// ─── Register ─────────────────────────────────────────────────
public record RegisterCommand(RegisterRequest Request) : IRequest<AuthResponse>;

public class RegisterCommandHandler(
    UserManager<ApplicationUser> userManager,
    ITokenService tokenService) : IRequestHandler<RegisterCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(RegisterCommand cmd, CancellationToken ct)
    {
        var user = new ApplicationUser
        {
            FirstName = cmd.Request.FirstName,
            LastName  = cmd.Request.LastName,
            Email     = cmd.Request.Email,
            UserName  = cmd.Request.Email,
            Role      = cmd.Request.Role
        };

        var result = await userManager.CreateAsync(user, cmd.Request.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Registration failed: {errors}");
        }

        var token = tokenService.GenerateToken(user);
        return new AuthResponse(token, user.Email!, $"{user.FirstName} {user.LastName}", user.Role, user.Id);
    }
}

// ─── Login ────────────────────────────────────────────────────
public record LoginCommand(LoginRequest Request) : IRequest<AuthResponse>;

public class LoginCommandHandler(
    UserManager<ApplicationUser> userManager,
    ITokenService tokenService) : IRequestHandler<LoginCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(LoginCommand cmd, CancellationToken ct)
    {
        var user = await userManager.FindByEmailAsync(cmd.Request.Email)
            ?? throw new UnauthorizedAccessException("Invalid credentials.");

        var valid = await userManager.CheckPasswordAsync(user, cmd.Request.Password);
        if (!valid) throw new UnauthorizedAccessException("Invalid credentials.");

        var token = tokenService.GenerateToken(user);
        return new AuthResponse(token, user.Email!, $"{user.FirstName} {user.LastName}", user.Role, user.Id);
    }
}
