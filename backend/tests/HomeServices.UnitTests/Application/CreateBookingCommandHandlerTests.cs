using AutoMapper;
using FluentAssertions;
using HomeServices.Application.Commands.Bookings;
using HomeServices.Application.DTOs;
using HomeServices.Application.Mappings;
using HomeServices.Domain.Entities;
using HomeServices.Domain.Enums;
using HomeServices.Domain.Interfaces;
using Moq;

namespace HomeServices.UnitTests.Application;

public class CreateBookingCommandHandlerTests
{
    private readonly Mock<IBookingRepository>  _bookingRepoMock  = new();
    private readonly Mock<IProviderRepository> _providerRepoMock = new();
    private readonly IMapper _mapper;

    public CreateBookingCommandHandlerTests()
    {
        _mapper = new MapperConfiguration(cfg =>
            cfg.AddProfile<MappingProfile>()).CreateMapper();
    }

    [Fact]
    public async Task Handle_ValidRequest_CreatesBookingAndReturnsDto()
    {
        // Arrange
        var clientId    = Guid.NewGuid();
        var providerId  = Guid.NewGuid();
        var provider    = new ProviderProfile
        {
            Id         = providerId,
            HourlyRate = 50m,
            User       = new ApplicationUser { FirstName = "Jane", LastName = "Doe" },
            Services   = []
        };

        var request = new CreateBookingRequest(
            ProviderProfileId: providerId,
            ServiceType:       ServiceType.Cleaning,
            ScheduledDate:     DateTime.UtcNow.AddDays(3),
            EstimatedHours:    2,
            ServiceAddress:    "123 Main St",
            Notes:             null);

        _providerRepoMock
            .Setup(r => r.GetByIdAsync(providerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(provider);

        _bookingRepoMock
            .Setup(r => r.AddAsync(It.IsAny<Booking>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _bookingRepoMock
            .Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var handler = new CreateBookingCommandHandler(
            _bookingRepoMock.Object, _providerRepoMock.Object, _mapper);

        // Act
        var result = await handler.Handle(new CreateBookingCommand(clientId, request), CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.TotalPrice.Should().Be(100m); // 50 * 2 hours
        result.ServiceType.Should().Be(ServiceType.Cleaning);
        result.Status.Should().Be(BookingStatus.Pending);

        _bookingRepoMock.Verify(r =>
            r.AddAsync(It.IsAny<Booking>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ProviderNotFound_ThrowsKeyNotFoundException()
    {
        // Arrange
        _providerRepoMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ProviderProfile?)null);

        var handler = new CreateBookingCommandHandler(
            _bookingRepoMock.Object, _providerRepoMock.Object, _mapper);

        var request = new CreateBookingRequest(
            Guid.NewGuid(), ServiceType.Cooking,
            DateTime.UtcNow.AddDays(1), 1, "Test Address", null);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            handler.Handle(new CreateBookingCommand(Guid.NewGuid(), request), CancellationToken.None));
    }
}
