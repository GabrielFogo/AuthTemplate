using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace AuthTemplate.CrossCutting.Extensions;

public static class ValidationExtensions
{
    public static IServiceCollection AddValidation(this IServiceCollection services, params Assembly[] assemblies)
    {
        services.AddValidatorsFromAssemblies(assemblies, ServiceLifetime.Scoped, includeInternalTypes: true);

        return services;
    }
}
