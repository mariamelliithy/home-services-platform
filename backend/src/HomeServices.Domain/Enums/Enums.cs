namespace HomeServices.Domain.Enums;

public enum ServiceType
{
    Cleaning = 1,
    Cooking = 2,
    Gardening = 3,
    Plumbing = 4,
    Electrical = 5,
    Painting = 6,
    Moving = 7,
    Babysitting = 8,
    PetCare = 9,
    Handyman = 10
}

public enum BookingStatus
{
    Pending = 1,
    Confirmed = 2,
    InProgress = 3,
    Completed = 4,
    Cancelled = 5,
    Rejected = 6
}

public enum UserRole
{
    Client = 1,
    Provider = 2,
    Admin = 3
}
