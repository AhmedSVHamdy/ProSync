using Application.Common.Behaviours;
using Application.Features.Authentication.Mappers;
using Application.Features.Authentication.Validators;
using Application.Features.Projects.Commands.CreateProject;
using Core.ServiceContracts.Core.Application.Contracts.Services;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddCoreServices(this IServiceCollection services, IConfiguration configuration)
        {
           

            services.AddValidatorsFromAssemblyContaining<RegisterRequestDtoValidator>();
            services.AddAutoMapper(cfg => { }, typeof(AuthMappingProfile).Assembly);
            // في WebApi أو Infrastructure DI
             services.AddMediatR(cfg =>
             {
                 cfg.RegisterServicesFromAssembly(typeof(CreateProjectCommand).Assembly);

                 cfg.AddOpenBehavior(typeof(UnhandledExceptionBehavior<,>));
                 cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
                 cfg.AddOpenBehavior(typeof(PerformanceBehavior<,>));
             });

            return services;
        }
    }
}
