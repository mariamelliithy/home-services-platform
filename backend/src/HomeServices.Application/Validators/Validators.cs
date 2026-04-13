using FluentValidation;
using HomeServices.Application.DTOs;

namespace HomeServices.Application.Validators;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .Matches("[A-Z]").WithMessage("Password must have at least one uppercase letter.")
            .Matches("[0-9]").WithMessage("Password must have at least one digit.");
        RuleFor(x => x.Role).IsInEnum();
    }
}

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public class CreateProviderProfileRequestValidator : AbstractValidator<CreateProviderProfileRequest>
{
    public CreateProviderProfileRequestValidator()
    {
        RuleFor(x => x.Bio).NotEmpty().MaximumLength(1000);
        RuleFor(x => x.HourlyRate).GreaterThan(0).LessThanOrEqualTo(10000);
        RuleFor(x => x.City).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Services).NotEmpty().WithMessage("At least one service type is required.");
    }
}

public class CreateBookingRequestValidator : AbstractValidator<CreateBookingRequest>
{
    public CreateBookingRequestValidator()
    {
        RuleFor(x => x.ProviderProfileId).NotEmpty();
        RuleFor(x => x.ServiceType).IsInEnum();
        RuleFor(x => x.ScheduledDate).GreaterThan(DateTime.UtcNow)
            .WithMessage("Scheduled date must be in the future.");
        RuleFor(x => x.EstimatedHours).InclusiveBetween(1, 24);
        RuleFor(x => x.ServiceAddress).NotEmpty().MaximumLength(300);
    }
}

public class CreateReviewRequestValidator : AbstractValidator<CreateReviewRequest>
{
    public CreateReviewRequestValidator()
    {
        RuleFor(x => x.BookingId).NotEmpty();
        RuleFor(x => x.Rating).InclusiveBetween(1, 5);
        RuleFor(x => x.Comment).MaximumLength(1000);
    }
}
