using Core.Application.Features.Projects.Commands.CreateProject;
using Core.Application.Mappers;
using Core.Application.ServiceContracts;
using Core.Application.Validators;
using Core.Domain.RepositoryContracts;
using Core.ServiceContracts.Core.Application.Contracts.Services;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddCoreServices(this IServiceCollection services, IConfiguration configuration)
        {
           

            services.AddValidatorsFromAssemblyContaining<RegisterRequestDtoValidator>();
            services.AddAutoMapper(cfg => { }, typeof(AuthMappingProfile).Assembly);
            // في WebApi أو Infrastructure DI
             services.AddMediatR(cfg =>
             cfg.RegisterServicesFromAssembly(typeof(CreateProjectCommand).Assembly));
            return services;
        }
    }
}
