using Application.Features.Notifications.Dto;
using AutoMapper;
using Domain.Notifications;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Notifications.Mapper
{
    public class NotificationProfile : Profile
    {
        public NotificationProfile()
        {
            CreateMap<Notification, NotificationResponseDto>();
        }
    }
}
