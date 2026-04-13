using HomeServices.Domain.Entities;
using HomeServices.Domain.Enums;
using HomeServices.Domain.Interfaces;
using HomeServices.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HomeServices.Infrastructure.Repositories;

// ─── Generic ──────────────────────────────────────────────────
public class Repository<T>(AppDbContext db) : IRepository<T> where T : class
{
    protected readonly AppDbContext _db = db;
    protected readonly DbSet<T> _set = db.Set<T>();

    public async Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _set.FindAsync([id], ct);

    public async Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default)
        => await _set.ToListAsync(ct);

    public async Task AddAsync(T entity, CancellationToken ct = default)
        => await _set.AddAsync(entity, ct);

    public void Update(T entity)
        => _set.Update(entity);

    public void Delete(T entity)
        => _set.Remove(entity);

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);
}

// ─── Provider Repository ──────────────────────────────────────
public class ProviderRepository(AppDbContext db)
    : Repository<ProviderProfile>(db), IProviderRepository
{
    public async Task<IEnumerable<ProviderProfile>> SearchAsync(
        ServiceType? serviceType,
        string? city,
        decimal? maxHourlyRate,
        CancellationToken ct = default)
    {
        var query = _db.ProviderProfiles
            .Include(p => p.User)
            .Include(p => p.Services)
            .Where(p => p.IsAvailable)
            .AsQueryable();

        if (serviceType.HasValue)
            query = query.Where(p => p.Services.Any(s => s.ServiceType == serviceType.Value));

        if (!string.IsNullOrWhiteSpace(city))
            query = query.Where(p => p.City.ToLower().Contains(city.ToLower()));

        if (maxHourlyRate.HasValue)
            query = query.Where(p => p.HourlyRate <= maxHourlyRate.Value);

        return await query.OrderByDescending(p => p.AverageRating).ToListAsync(ct);
    }

    public async Task<ProviderProfile?> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
        => await _db.ProviderProfiles
            .Include(p => p.User)
            .Include(p => p.Services)
            .FirstOrDefaultAsync(p => p.UserId == userId, ct);

    public new async Task<ProviderProfile?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _db.ProviderProfiles
            .Include(p => p.User)
            .Include(p => p.Services)
            .Include(p => p.Reviews)
            .FirstOrDefaultAsync(p => p.Id == id, ct);
}

// ─── Booking Repository ───────────────────────────────────────
public class BookingRepository(AppDbContext db)
    : Repository<Booking>(db), IBookingRepository
{
    public async Task<IEnumerable<Booking>> GetByClientIdAsync(Guid clientId, CancellationToken ct = default)
        => await _db.Bookings
            .Include(b => b.Client)
            .Include(b => b.Provider).ThenInclude(p => p.User)
            .Where(b => b.ClientId == clientId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(ct);

    public async Task<IEnumerable<Booking>> GetByProviderIdAsync(Guid providerProfileId, CancellationToken ct = default)
        => await _db.Bookings
            .Include(b => b.Client)
            .Include(b => b.Provider).ThenInclude(p => p.User)
            .Where(b => b.ProviderProfileId == providerProfileId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(ct);
}
