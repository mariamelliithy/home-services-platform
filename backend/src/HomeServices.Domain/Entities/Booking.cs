using HomeServices.Domain.Common;
using HomeServices.Domain.Enums;

namespace HomeServices.Domain.Entities;

public class Booking : BaseEntity
{
    public Guid ClientId { get; set; }
    public Guid ProviderProfileId { get; set; }
    public ServiceType ServiceType { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    public DateTime ScheduledDate { get; set; }
    public int EstimatedHours { get; set; }
    public decimal TotalPrice { get; set; }
    public string ServiceAddress { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    // Navigation
    public ApplicationUser Client { get; set; } = null!;
    public ProviderProfile Provider { get; set; } = null!;
    public Review? Review { get; set; }
}
