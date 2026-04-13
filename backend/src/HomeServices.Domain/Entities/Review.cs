using HomeServices.Domain.Common;

namespace HomeServices.Domain.Entities;

public class Review : BaseEntity
{
    public Guid BookingId { get; set; }
    public Guid ReviewerId { get; set; }
    public Guid ProviderProfileId { get; set; }
    public int Rating { get; set; }        // 1–5
    public string? Comment { get; set; }

    // Navigation
    public Booking Booking { get; set; } = null!;
    public ApplicationUser Reviewer { get; set; } = null!;
    public ProviderProfile ProviderProfile { get; set; } = null!;
}
