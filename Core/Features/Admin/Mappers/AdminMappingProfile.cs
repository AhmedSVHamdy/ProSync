using Application.Features.Authentication.Authentication;
using AutoMapper;
using Domain.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Admin.Mappers
{
    public class AdminMappingProfile : Profile
    {
        public AdminMappingProfile()
        {
            CreateMap<User, UserProfileResponseDto>()
                .ForMember(dest => dest.TenantName, opt => opt.MapFrom(src => src.Tenant.Name));
        }
    }

}