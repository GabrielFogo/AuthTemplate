using AuthTemplate.Application;
using AuthTemplate.Application.Common.Interfaces;
using AuthTemplate.CrossCutting.Cqrs;
using AuthTemplate.CrossCutting.Extensions;
using AuthTemplate.CrossCutting.Services;
using AuthTemplate.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AuthTemplate.CrossCutting;

public static class DependencyInjection
{
    public static IServiceCollection AddCrossCutting(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IRequestContextService, RequestContextService>();

        services.AddCqrs(ApplicationAssemblyReference.Assembly);
        services.AddValidation(ApplicationAssemblyReference.Assembly);

        services.AddJwtAuthentication(configuration);
        services.AddSwaggerDocumentation();

        return services;
    }
}
