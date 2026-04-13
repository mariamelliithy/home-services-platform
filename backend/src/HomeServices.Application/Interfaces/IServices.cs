using HomeServices.Domain.Entities;

namespace HomeServices.Application.Interfaces;

public interface ITokenService
{
    string GenerateToken(ApplicationUser user);
}

public interface ICacheService
{
    Task<T?> GetAsync<T>(string key, CancellationToken ct = default);
    Task SetAsync<T>(string key, T value, TimeSpan? expiry = null, CancellationToken ct = default);
    Task RemoveAsync(string key, CancellationToken ct = default);
}
