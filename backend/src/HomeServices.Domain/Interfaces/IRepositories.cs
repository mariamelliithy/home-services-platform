using HomeServices.Domain.Entities;
using HomeServices.Domain.Enums;

namespace HomeServices.Domain.Interfaces;

public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(T entity, CancellationToken ct = default);
    void Update(T entity);
    void Delete(T entity);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

public interface IProviderRepository : IRepository<ProviderProfile>
{
    Task<IEnumerable<ProviderProfile>> SearchAsync(
        ServiceType? serviceType,
        string? city,
        decimal? maxHourlyRate,
        CancellationToken ct = default);

    Task<ProviderProfile?> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
}

public interface IBookingRepository : IRepository<Booking>
{
    Task<IEnumerable<Booking>> GetByClientIdAsync(Guid clientId, CancellationToken ct = default);
    Task<IEnumerable<Booking>> GetByProviderIdAsync(Guid providerProfileId, CancellationToken ct = default);
}
