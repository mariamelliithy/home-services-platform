using HomeServices.Domain.Common;
using HomeServices.Domain.Enums;

namespace HomeServices.Domain.Entities;

public class ProviderProfile : BaseEntity
{
    public Guid UserId { get; set; }
    public string Bio { get; set; } = string.Empty;
    public decimal HourlyRate { get; set; }
    public double AverageRating { get; set; }
    public int TotalReviews { get; set; }
    public bool IsAvailable { get; set; } = true;
    public string City { get; set; } = string.Empty;
    public string? Address { get; set; }

    // Services this provider offers
    public ICollection<ProviderService> Services { get; set; } = [];

    // Navigation
    public ApplicationUser User { get; set; } = null!;
    public ICollection<Booking> Bookings { get; set; } = [];
    public ICollection<Review> Reviews { get; set; } = [];
}

public class ProviderService : BaseEntity
{
    public Guid ProviderProfileId { get; set; }
    public ServiceType ServiceType { get; set; }
    public string? Description { get; set; }

    // Navigation
    public ProviderProfile ProviderProfile { get; set; } = null!;
}
