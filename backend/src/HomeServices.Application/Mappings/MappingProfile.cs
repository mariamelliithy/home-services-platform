using AutoMapper;
using HomeServices.Application.DTOs;
using HomeServices.Domain.Entities;

namespace HomeServices.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<ProviderProfile, ProviderDto>()
            .ForMember(d => d.FullName,
                o => o.MapFrom(s => $"{s.User.FirstName} {s.User.LastName}"))
            .ForMember(d => d.ProfilePictureUrl,
                o => o.MapFrom(s => s.User.ProfilePictureUrl))
            .ForMember(d => d.Services,
                o => o.MapFrom(s => s.Services.Select(ps => ps.ServiceType)));

        CreateMap<Booking, BookingDto>()
            .ForMember(d => d.ClientName,
                o => o.MapFrom(s => $"{s.Client.FirstName} {s.Client.LastName}"))
            .ForMember(d => d.ProviderName,
                o => o.MapFrom(s => $"{s.Provider.User.FirstName} {s.Provider.User.LastName}"));

        CreateMap<Review, ReviewDto>()
            .ForMember(d => d.ReviewerName,
                o => o.MapFrom(s => $"{s.Reviewer.FirstName} {s.Reviewer.LastName}"));
    }
}
