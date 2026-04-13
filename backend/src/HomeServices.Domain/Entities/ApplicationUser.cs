using HomeServices.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace HomeServices.Domain.Entities;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? ProfilePictureUrl { get; set; }
    public UserRole Role { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation
    public ProviderProfile? ProviderProfile { get; set; }
    public ICollection<Booking> ClientBookings { get; set; } = [];
    public ICollection<Review> ReviewsGiven { get; set; } = [];
}
