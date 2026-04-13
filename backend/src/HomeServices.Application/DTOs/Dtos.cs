using HomeServices.Domain.Enums;

namespace HomeServices.Application.DTOs;

// ─── Auth ─────────────────────────────────────────────────────
public record RegisterRequest(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    UserRole Role);

public record LoginRequest(string Email, string Password);

public record AuthResponse(
    string Token,
    string Email,
    string FullName,
    UserRole Role,
    Guid UserId);

// ─── Provider ─────────────────────────────────────────────────
public record ProviderDto(
    Guid Id,
    Guid UserId,
    string FullName,
    string? ProfilePictureUrl,
    string Bio,
    decimal HourlyRate,
    double AverageRating,
    int TotalReviews,
    bool IsAvailable,
    string City,
    IEnumerable<ServiceType> Services);

public record CreateProviderProfileRequest(
    string Bio,
    decimal HourlyRate,
    string City,
    string? Address,
    IEnumerable<ServiceType> Services);

public record UpdateProviderProfileRequest(
    string? Bio,
    decimal? HourlyRate,
    string? City,
    string? Address,
    bool? IsAvailable,
    IEnumerable<ServiceType>? Services);

// ─── Booking ──────────────────────────────────────────────────
public record BookingDto(
    Guid Id,
    Guid ClientId,
    string ClientName,
    Guid ProviderProfileId,
    string ProviderName,
    ServiceType ServiceType,
    BookingStatus Status,
    DateTime ScheduledDate,
    int EstimatedHours,
    decimal TotalPrice,
    string ServiceAddress,
    string? Notes,
    DateTime CreatedAt);

public record CreateBookingRequest(
    Guid ProviderProfileId,
    ServiceType ServiceType,
    DateTime ScheduledDate,
    int EstimatedHours,
    string ServiceAddress,
    string? Notes);

public record UpdateBookingStatusRequest(BookingStatus Status);

// ─── Review ───────────────────────────────────────────────────
public record ReviewDto(
    Guid Id,
    string ReviewerName,
    int Rating,
    string? Comment,
    DateTime CreatedAt);

public record CreateReviewRequest(
    Guid BookingId,
    int Rating,
    string? Comment);

// ─── Shared ───────────────────────────────────────────────────
public record PagedResult<T>(
    IEnumerable<T> Items,
    int TotalCount,
    int Page,
    int PageSize)
{
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}
