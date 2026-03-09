using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using TechCommerce.Application.Contracts;
using TechCommerce.Application.Features;

namespace TechCommerce.Application;

public static class ServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<ICategoryService, CategoryService>();

        return services;
    }
}
